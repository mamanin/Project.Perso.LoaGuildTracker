package handlers

import (
	"strings"
	"wildgrowth/bot/internal/commands"
	"wildgrowth/bot/internal/config"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

// HandleMessage handles incoming Discord messages
func HandleMessage(s *discordgo.Session, m *discordgo.MessageCreate, cfg *config.Config, log *observability.LogSink) {
	if !isAllowedMessage(s, m, cfg) {
		return
	}

	content := strings.TrimPrefix(m.Content, cfg.Discord.BotPrefix)
	parts := strings.Fields(content)

	if len(parts) == 0 {
		return
	}

	command := strings.ToLower(parts[0])
	args := parts[1:]
	_ = args // Currently unused, but can be used for commands with arguments

	log.Debug("Received command: %s from user: %s#%s", command, m.Author.Username, m.Author.Discriminator)

	switch strings.ToLower(command) {
	case "ping":
		commands.PingCommand(s, m, log)
	default:
		// TODO: implement help command or unknown command response
		return
	}
}

// isAllowedMessage checks if the message should be processed
func isAllowedMessage(s *discordgo.Session, m *discordgo.MessageCreate, cfg *config.Config) bool {
	if m.Author.ID == s.State.User.ID {
		return false
	}

	if m.Author.Bot {
		return false
	}

	if !strings.HasPrefix(m.Content, cfg.Discord.BotPrefix) {
		return false
	}

	return true
}
