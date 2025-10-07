package main

import (
	"context"
	"os"
	"os/signal"
	"syscall"
	"time"
	"wildgrowth/bot/internal/azure"
	"wildgrowth/bot/internal/bot"
	"wildgrowth/bot/internal/config"
	"wildgrowth/bot/internal/health"
	"wildgrowth/bot/internal/health/probes"
	"wildgrowth/bot/internal/observability"

	"github.com/joho/godotenv"
)

// main is the entry point for the WildGrowth Discord Bot application.
func main() {
	_ = godotenv.Load(".env.local") // For local development

	otelCtx, cancel := context.WithCancel(context.Background())
	defer cancel()
	log, err := observability.NewOtelLogger(otelCtx)
	if err != nil {
		panic("Failed to initialize OpenTelemetry logger: " + err.Error())
	}

	credentials, err := azure.NewIdentityCredentials()
	if err != nil {
		log.Fatal(err, "Failed to get Azure credentials: %v", err)
	}

	configCtx, cancel := context.WithTimeout(context.Background(), 30*time.Second)
	defer cancel()

	cfg, err := config.Load(configCtx, credentials)
	if err != nil {
		log.Fatal(err, "Failed to load configuration: %v", err)
	}

	discordBot, err := bot.NewBot(cfg, log)
	if err != nil {
		log.Fatal(err, "Failed to create Discord bot: %v", err)
	}

	healthManager, err := health.NewManager(discordBot.Session(), log)
	if err != nil {
		log.Fatal(err, "Failed to initialize health checks: %v", err)
	}

	if err := healthManager.Start(); err != nil {
		log.Fatal(err, "Failed to start health probes: %v", err)
	}

	if err := discordBot.Start(); err != nil {
		log.Fatal(err, "Failed to start Discord bot: %v", err)
		if err := healthManager.MarkProbeAs("StartUp", probes.ProbeStatusFailed); err != nil {
			log.Error(err, "Unable to mark StartUp probe as failed: %v", err)
		}
	}

	if err := healthManager.MarkProbeAs("StartUp", probes.ProbeStatusReady); err != nil {
		log.Error(err, "Unable to mark StartUp probe as ready: %v", err)
	}

	stop := make(chan os.Signal, 1)
	signal.Notify(stop, os.Interrupt, syscall.SIGTERM)

	<-stop

	log.Info("Shutting down bot...")

	if err := discordBot.Stop(); err != nil {
		log.Error(err, "Error during bot shutdown: %v", err)
	}

	if err := healthManager.Stop(); err != nil {
		log.Error(err, "Error stopping health manager: %v", err)
	}
}
