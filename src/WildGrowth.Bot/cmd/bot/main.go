package main

import (
	"context"
	"os"
	"os/signal"
	"syscall"

	"github.com/joho/godotenv"
)

// main is the entry point for the WildGrowth discord Bot application.
func main() {
	_ = godotenv.Load(".env.local") // For local development

	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()

	app, err := NewApp(ctx)
	if err != nil {
		panic("Failed to initialize application: " + err.Error())
	}

	if err := app.Start(ctx); err != nil {
		panic("Failed to start application: " + err.Error())
	}

	stop := make(chan os.Signal, 1)
	signal.Notify(stop, os.Interrupt, syscall.SIGTERM)
	<-stop

	app.Stop(ctx)
}
