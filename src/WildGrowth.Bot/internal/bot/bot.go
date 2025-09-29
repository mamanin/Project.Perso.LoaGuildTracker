package bot

import (
	"fmt"
	"wildgrowth/bot/internal/bot/handlers"
	"wildgrowth/bot/internal/config"
	"wildgrowth/bot/pkg/logger"

	"github.com/bwmarrin/discordgo"
)

// Bot represents the Discord bot instance
type Bot struct {
	session *discordgo.Session
	config  *config.Config
	logger  *logger.Logger
}

// New creates a new Bot instance with the provided configuration
func New(cfg *config.Config, log *logger.Logger) (*Bot, error) {
	if cfg == nil {
		return nil, fmt.Errorf("config cannot be nil")
	}

	if cfg.Discord.Token == "" {
		return nil, fmt.Errorf("discord token is required")
	}

	session, err := discordgo.New("Bot " + cfg.Discord.Token)
	if err != nil {
		return nil, fmt.Errorf("failed to create Discord session: %w", err)
	}

	session.Identify.Intents = discordgo.IntentsGuildMessages |
		discordgo.IntentsDirectMessages |
		discordgo.IntentsMessageContent

	return &Bot{
		session: session,
		config:  cfg,
		logger:  log,
	}, nil
}

// Start starts the bot and opens the websocket connection
func (b *Bot) Start() error {
	b.session.AddHandler(func(s *discordgo.Session, m *discordgo.MessageCreate) {
		handlers.HandleMessage(s, m, b.config, b.logger)
	})

	if err := b.session.Open(); err != nil {
		return fmt.Errorf("failed to open Discord connection: %w", err)
	}

	b.logger.Info("Discord bot started successfully")
	return nil
}

// Stop gracefully stops the bot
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

// Session returns the Discord session for advanced usage
func (b *Bot) Session() *discordgo.Session {
	return b.session
}
