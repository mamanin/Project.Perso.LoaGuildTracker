package discord

import (
	"context"
	"fmt"
	"wildgrowth/bot/internal/discord/handlers"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

// Config holds the configuration for discord.
type Config struct {
	Token  string
	Prefix string
}

// Bot represents the discord bot instance.
type Bot struct {
	config     Config
	session    *discordgo.Session
	publisher  *messaging.Publisher  // publisher for the command queue
	subscriber *messaging.Subscriber // subscriber for the event notify queue
	logger     observability.Logger
}

// NewBot creates a new Bot instance with the provided configuration.
func NewBot(cfg Config, p *messaging.Publisher, s *messaging.Subscriber, log observability.Logger) (*Bot, error) {
	session, err := discordgo.New("Bot " + cfg.Token)
	if err != nil {
		return nil, fmt.Errorf("failed to create discord session: %w", err)
	}

	session.Identify.Intents = discordgo.IntentsGuildMessages |
		discordgo.IntentsDirectMessages |
		discordgo.IntentsMessageContent

	return &Bot{
		config:     cfg,
		session:    session,
		publisher:  p,
		subscriber: s,
		logger:     log,
	}, nil
}

// Start starts the bot and opens the websocket connection.
func (b *Bot) Start() error {
	b.session.AddHandler(func(s *discordgo.Session, m *discordgo.MessageCreate) {
		handlers.HandleCommand(s, m, b.config.Prefix, b.publisher, b.logger)
	})

	b.subscriber.AddHandler(func(msg *messaging.MessageEnvelope) error {
		return handlers.HandleNotification(b.session, msg, b.logger)
	})

	if err := b.session.Open(); err != nil {
		return fmt.Errorf("failed to open discord connection: %w", err)
	}

	if err := b.subscriber.Start(); err != nil {
		return fmt.Errorf("failed to start subscriber: %w", err)
	}

	b.logger.Info("Discord bot started successfully")
	return nil
}

// Stop gracefully stops the bot.
func (b *Bot) Stop(ctx context.Context) error {
	if b.session == nil {
		return nil
	}

	if err := b.session.Close(); err != nil {
		return fmt.Errorf("failed to close discord session: %w", err)
	}

	if err := b.subscriber.Close(ctx); err != nil {
		return fmt.Errorf("failed to close subscriber: %w", err)
	}

	b.logger.Info("Discord bot stopped successfully")
	return nil
}

// Session returns the discord session for advanced usage.
func (b *Bot) Session() *discordgo.Session {
	return b.session
}
