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
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/observability"
)

// App represents the entire application with all its dependencies.
type App struct {
	logger observability.Logger
	bot    *discord.Bot
	sbc    *servicebus.Client
	sbp    *messaging.Publisher
	sbs    *messaging.Subscriber
	hm     *health.Manager
}

// NewApp creates and initializes a new App instance with all dependencies.
func NewApp(ctx context.Context) (*App, error) {
	lToCtx, bCancel := context.WithTimeout(ctx, 10*time.Second)
	defer bCancel()

	log, err := observability.NewOtelLogger(lToCtx)
	if err != nil {
		return nil, fmt.Errorf("failed to initialize open telemetry logger: %w", err)
	}

	cred, err := azure.NewIdentityCredentials()
	if err != nil {
		return nil, fmt.Errorf("failed to get azure credentials: %w", err)
	}

	cfg, err := LoadConfig(cred)
	if err != nil {
		return nil, fmt.Errorf("failed to load configuration: %w", err)
	}

	app := &App{logger: log}

	if err := app.initializeServiceBus(cred, cfg.HasAspireHost(), cfg.ServiceBus); err != nil {
		return nil, fmt.Errorf("failed to initialize service bus: %w", err)
	}

	if err := app.initializeBot(cfg.Bot); err != nil {
		return nil, fmt.Errorf("failed to initialize discord bot: %w", err)
	}

	if err := app.initializeHealthManager(); err != nil {
		return nil, fmt.Errorf("failed to initialize health manager: %w", err)
	}

	return app, nil
}

// initializeServiceBus sets up the Service Bus client and sender.
func (a *App) initializeServiceBus(cred azure.IdentityCredentials, ah bool, cfg servicebus.Config) error {
	var err error

	if ah {
		a.sbc, err = servicebus.NewLocalClient(a.logger)
		if err != nil {
			return fmt.Errorf("failed to create local service bus client: %w", err)
		}
	} else {
		a.sbc, err = servicebus.NewClient(cred, cfg, a.logger)
		if err != nil {
			return fmt.Errorf("failed to create service bus client: %w", err)
		}
	}

	a.sbp, err = messaging.NewPublisher(a.sbc, cfg.EventCommandQueueName)
	if err != nil {
		return fmt.Errorf("failed to create queue sender: %w", err)
	}

	a.sbs, err = messaging.NewSubscriber(a.sbc, a.logger, cfg.EventNotifyQueueName)
	if err != nil {
		return fmt.Errorf("failed to create queue subscriber: %w", err)
	}

	return nil
}

// initializeBot sets up the discord bot.
func (a *App) initializeBot(cfg discord.Config) error {
	var err error

	a.bot, err = discord.NewBot(cfg, a.sbp, a.sbs, a.logger)
	if err != nil {
		return fmt.Errorf("failed to create discord bot: %w", err)
	}

	return nil
}

// initializeHealthManager sets up the health check manager.
func (a *App) initializeHealthManager() error {
	var err error

	a.hm, err = health.NewManager(a.bot.Session(), a.logger)
	if err != nil {
		return fmt.Errorf("failed to create health manager: %w", err)
	}

	return nil
}

// Start starts all application services.
func (a *App) Start(ctx context.Context) error {
	if err := a.hm.StartProbes(ctx); err != nil {
		return fmt.Errorf("failed to start health probes: %w", err)
	}

	if err := a.bot.Start(); err != nil {
		if markErr := a.hm.MarkProbeAs(probes.StartupProbeName, probes.ProbeStatusFailed); markErr != nil {
			a.logger.Error(markErr, "Unable to mark startup probe as failed: %v", markErr)
		}

		bToCtx, bCancel := context.WithTimeout(ctx, 10*time.Second)
		defer bCancel()

		if stpErr := a.bot.Stop(bToCtx); stpErr != nil {
			a.logger.Error(stpErr, "Error during bot shutdown after failed start: %v", stpErr)
		}
		return fmt.Errorf("failed to start discord bot: %w", err)
	}

	if err := a.hm.MarkProbeAs(probes.StartupProbeName, probes.ProbeStatusReady); err != nil {
		a.logger.Error(err, "Unable to mark startup probe as ready: %v", err)
	}

	a.logger.Info("Application started successfully")
	return nil
}

// Stop gracefully shuts down all application services.
func (a *App) Stop(ctx context.Context) {
	a.logger.Info("Shutting down application...")

	if err := a.hm.StopProbes(); err != nil {
		a.logger.Error(err, "Error stopping health manager: %v", err)
	}

	bToCtx, bCancel := context.WithTimeout(ctx, 10*time.Second)
	defer bCancel()

	if err := a.bot.Stop(bToCtx); err != nil {
		a.logger.Error(err, "Error during bot shutdown: %v", err)
	}

	sToCtx, sCancel := context.WithTimeout(ctx, 5*time.Second)
	defer sCancel()

	if err := a.sbp.Close(sToCtx); err != nil {
		a.logger.Error(err, "Error closing service bus sender: %v", err)
	}

	cToCtx, cCancel := context.WithTimeout(ctx, 5*time.Second)
	defer cCancel()

	if err := a.sbc.Close(cToCtx); err != nil {
		a.logger.Error(err, "Error closing service bus client: %v", err)
	}

	a.logger.Info("Application shutdown complete")
}
