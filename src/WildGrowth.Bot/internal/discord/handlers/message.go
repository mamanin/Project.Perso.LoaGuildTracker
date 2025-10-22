package handlers

import (
	"context"
	"strings"
	"time"
	"wildgrowth/bot/internal/azure/servicebus"
	"wildgrowth/bot/internal/commands"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

// HandleMessage handles incoming Discord messages.
func HandleMessage(s *discordgo.Session, m *discordgo.MessageCreate, prefix string, sbs *servicebus.Sender, log observability.Logger) {
	if !isAllowedMessage(s, m, prefix) {
		return
	}

	content := strings.TrimPrefix(m.Content, prefix)
	parts := strings.Fields(content)

	if len(parts) == 0 {
		return
	}

	command := strings.ToLower(parts[0])
	args := parts[1:]

	log.Debug("Received '%s' command from user: '%s'", command, m.Author.Username)

	timeoutCtx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer cancel()

	switch strings.ToLower(command) {
	case commands.PingCommandName:
		commands.PingCommand(s, m, log)
	case commands.RegisterServerCommandName:
		commands.RegisterServerCommand(timeoutCtx, s, m, sbs, log, args)
	case commands.RegisterChannelCommandName:
		commands.RegisterChannelCommand(timeoutCtx, s, m, sbs, log)
	default:
		// TODO: implement help command or unknown command response
		return
	}
}

// isAllowedMessage checks if the message should be processed.
func isAllowedMessage(s *discordgo.Session, m *discordgo.MessageCreate, prefix string) bool {
	if m.Author.ID == s.State.User.ID {
		return false
	}

	if m.Author.Bot {
		return false
	}

	if !strings.HasPrefix(m.Content, prefix) {
		return false
	}

	return true
}
