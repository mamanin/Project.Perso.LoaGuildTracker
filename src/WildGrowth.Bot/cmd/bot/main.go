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
    "wildgrowth/bot/pkg/logger"

    "github.com/joho/godotenv"
)

// main is the entry point for the WildGrowth Discord Bot application.
func main() {
    _ = godotenv.Load(".env.local") // For local development
    log := logger.New(logger.INFO)

    credentials, err := azure.NewIdentityCredentials()
    if err != nil {
        log.Fatal("Failed to get Azure credentials: %v", err)
    }

    configCtx, cancel := context.WithTimeout(context.Background(), 30*time.Second)
    defer cancel()

    cfg, err := config.Load(configCtx, credentials)
    if err != nil {
        log.Fatal("Failed to load configuration: %v", err)
    }

    discordBot, err := bot.New(cfg, log)
    if err != nil {
        log.Fatal("Failed to create Discord bot: %v", err)
    }

    if err := discordBot.Start(); err != nil {
        log.Fatal("Failed to start Discord bot: %v", err)
    }

    stop := make(chan os.Signal, 1)
    signal.Notify(stop, os.Interrupt, syscall.SIGTERM)

    <-stop

    log.Info("Shutting down bot...")
    if err := discordBot.Stop(); err != nil {
        log.Error("Error during bot shutdown: %v", err)
    }
}
