package main

import (
	"context"
	"os"
	"os/signal"
	"syscall"
	"wildgrowth/bot/internal/azure"
	"wildgrowth/bot/internal/config"
	"wildgrowth/bot/internal/discord"
	"wildgrowth/bot/internal/health"
	"wildgrowth/bot/internal/health/probes"
	"wildgrowth/bot/internal/observability"

	"github.com/joho/godotenv"
)

// main is the entry point for the WildGrowth Discord Bot application.
func main() {
	_ = godotenv.Load(".env.local") // For local development

	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()

	log, err := observability.NewOtelLogger(ctx)
	if err != nil {
		panic("Failed to initialize OpenTelemetry logger: " + err.Error())
	}

	cred, err := azure.NewIdentityCredentials()
	if err != nil {
		log.Fatal(err, "Failed to get Azure credentials: %v", err)
	}

	cfg, err := config.Load(cred)
	if err != nil {
		log.Fatal(err, "Failed to load configuration: %v", err)
	}

	bot, err := discord.NewBot(cfg, log)
	if err != nil {
		log.Fatal(err, "Failed to create Discord bot: %v", err)
	}

	manager, err := health.NewManager(bot.Session(), log)
	if err != nil {
		log.Fatal(err, "Failed to initialize health checks: %v", err)
	}

	if err := manager.StartProbes(); err != nil {
		log.Fatal(err, "Failed to start health probes: %v", err)
	}

	if err := bot.Start(); err != nil {
		log.Fatal(err, "Failed to start Discord bot: %v", err)
		if err := manager.MarkProbeAs("Startup", probes.ProbeStatusFailed); err != nil {
			log.Error(err, "Unable to mark Startup probe as failed: %v", err)
		}
	}

	if err := manager.MarkProbeAs("Startup", probes.ProbeStatusReady); err != nil {
		log.Error(err, "Unable to mark Startup probe as ready: %v", err)
	}

	stop := make(chan os.Signal, 1)
	signal.Notify(stop, os.Interrupt, syscall.SIGTERM)

	<-stop

	log.Info("Shutting down bot...")

	if err := bot.Stop(); err != nil {
		log.Error(err, "Error during bot shutdown: %v", err)
	}

	if err := manager.StopProbes(); err != nil {
		log.Error(err, "Error stopping health manager: %v", err)
	}
}
