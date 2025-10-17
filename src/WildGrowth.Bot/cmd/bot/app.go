package main

import (
	"context"
	"fmt"
	"time"
	"wildgrowth/bot/internal/azure"
	"wildgrowth/bot/internal/azure/servicebus"
	"wildgrowth/bot/internal/discord"
	"wildgrowth/bot/internal/health"
	"wildgrowth/bot/internal/health/probes"
	"wildgrowth/bot/internal/observability"
)

// App represents the entire application with all its dependencies.
type App struct {
	logger    observability.Logger
	bot       *discord.Bot
	sbClient  *servicebus.Client
	sbSender  *servicebus.Sender
	healthMgr *health.Manager
}

// NewApp creates and initializes a new App instance with all dependencies.
func NewApp(ctx context.Context) (*App, error) {
	log, err := observability.NewOtelLogger(ctx)
	if err != nil {
		return nil, fmt.Errorf("failed to initialize OpenTelemetry logger: %w", err)
	}

	cred, err := azure.NewIdentityCredentials()
	if err != nil {
		return nil, fmt.Errorf("failed to get Azure credentials: %w", err)
	}

	cfg, err := LoadConfig(cred)
	if err != nil {
		return nil, fmt.Errorf("failed to load configuration: %w", err)
	}

	app := &App{logger: log}

	if err := app.initializeServiceBus(cred, cfg.ServiceBus); err != nil {
		return nil, fmt.Errorf("failed to initialize Service Bus: %w", err)
	}

	if err := app.initializeBot(cfg.Bot); err != nil {
		return nil, fmt.Errorf("failed to initialize Discord bot: %w", err)
	}

	if err := app.initializeHealthManager(); err != nil {
		return nil, fmt.Errorf("failed to initialize health manager: %w", err)
	}

	return app, nil
}

// initializeServiceBus sets up the Service Bus client and sender.
func (a *App) initializeServiceBus(cred azure.IdentityCredentials, cfg servicebus.Config) error {
	var err error

	a.sbClient, err = servicebus.NewClient(cred, cfg, a.logger)
	if err != nil {
		return fmt.Errorf("failed to create Service Bus client: %w", err)
	}

	a.sbSender, err = servicebus.NewSender(a.sbClient, cfg.EventCommandQueueName)
	if err != nil {
		return fmt.Errorf("failed to create Service Bus sender: %w", err)
	}

	return nil
}

// initializeBot sets up the Discord bot.
func (a *App) initializeBot(cfg discord.Config) error {
	var err error

	a.bot, err = discord.NewBot(cfg, a.sbSender, a.logger)
	if err != nil {
		return fmt.Errorf("failed to create Discord bot: %w", err)
	}

	return nil
}

// initializeHealthManager sets up the health check manager.
func (a *App) initializeHealthManager() error {
	var err error

	a.healthMgr, err = health.NewManager(a.bot.Session(), a.logger)
	if err != nil {
		return fmt.Errorf("failed to create health manager: %w", err)
	}

	return nil
}

// Start starts all application services.
func (a *App) Start() error {
	if err := a.healthMgr.StartProbes(); err != nil {
		return fmt.Errorf("failed to start health probes: %w", err)
	}

	if err := a.bot.Start(); err != nil {
		if markErr := a.healthMgr.MarkProbeAs("Startup", probes.ProbeStatusFailed); markErr != nil {
			a.logger.Error(markErr, "Unable to mark Startup probe as failed: %v", markErr)
		}
		return fmt.Errorf("failed to start Discord bot: %w", err)
	}

	if err := a.healthMgr.MarkProbeAs("Startup", probes.ProbeStatusReady); err != nil {
		a.logger.Error(err, "Unable to mark Startup probe as ready: %v", err)
	}

	a.logger.Info("Application started successfully")
	return nil
}

// Stop gracefully shuts down all application services.
func (a *App) Stop(ctx context.Context) {
	a.logger.Info("Shutting down application...")

	if err := a.healthMgr.StopProbes(); err != nil {
		a.logger.Error(err, "Error stopping health manager: %v", err)
	}

	if err := a.bot.Stop(); err != nil {
		a.logger.Error(err, "Error during bot shutdown: %v", err)
	}

	sToCtx, sCancel := context.WithTimeout(ctx, 5*time.Second)
	defer sCancel()

	if err := a.sbSender.Close(sToCtx); err != nil {
		a.logger.Error(err, "Error closing Service Bus sender: %v", err)
	}

	cToCtx, cCancel := context.WithTimeout(ctx, 5*time.Second)
	defer cCancel()

	if err := a.sbClient.Close(cToCtx); err != nil {
		a.logger.Error(err, "Error closing Service Bus client: %v", err)
	}

	a.logger.Info("Application shutdown complete")
}
