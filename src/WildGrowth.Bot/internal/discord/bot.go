package discord

import (
	"fmt"
	"wildgrowth/bot/internal/azure/servicebus"
	"wildgrowth/bot/internal/discord/handlers"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

// Config holds the configuration for Discord.
type Config struct {
	Token  string
	Prefix string
}

// Bot represents the Discord bot instance.
type Bot struct {
	config  Config
	session *discordgo.Session
	sender  *servicebus.Sender // sender for the command queue
	logger  observability.Logger
}

// NewBot creates a new Bot instance with the provided configuration.
func NewBot(cfg Config, sbs *servicebus.Sender, log observability.Logger) (*Bot, error) {
	session, err := discordgo.New("Bot " + cfg.Token)
	if err != nil {
		return nil, fmt.Errorf("failed to create Discord session: %w", err)
	}

	session.Identify.Intents = discordgo.IntentsGuildMessages |
		discordgo.IntentsDirectMessages |
		discordgo.IntentsMessageContent

	return &Bot{
		config:  cfg,
		session: session,
		sender:  sbs,
		logger:  log,
	}, nil
}

// Start starts the bot and opens the websocket connection.
func (b *Bot) Start() error {
	b.session.AddHandler(func(s *discordgo.Session, m *discordgo.MessageCreate) {
		handlers.HandleMessage(s, m, b.config.Prefix, b.sender, b.logger)
	})

	if err := b.session.Open(); err != nil {
		return fmt.Errorf("failed to open Discord connection: %w", err)
	}

	b.logger.Info("Discord bot started successfully")
	return nil
}

// Stop gracefully stops the bot.
func (b *Bot) Stop() error {
	if b.session == nil {
		return nil
	}

	if err := b.session.Close(); err != nil {
		return fmt.Errorf("failed to close Discord session: %w", err)
	}

	b.logger.Info("Discord bot stopped successfully")
	return nil
}

// Session returns the Discord session for advanced usage.
func (b *Bot) Session() *discordgo.Session {
	return b.session
}
