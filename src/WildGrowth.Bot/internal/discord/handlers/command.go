package handlers

import (
	"context"
	"strings"
	"time"
	"wildgrowth/bot/internal/commands"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

// HandleCommand handles incoming discord messages.
func HandleCommand(s *discordgo.Session, m *discordgo.MessageCreate, prefix string, p *messaging.Publisher, log observability.Logger) {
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

	log.Debug("Received command '%s' from user: '%s'", command, m.Author.Username)

	toCtx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer cancel()

	switch strings.ToLower(command) {
	case commands.PingCommandName:
		commands.PingCommand(s, m, log)
	case commands.RegisterServerCommandName:
		commands.RegisterServerCommand(toCtx, s, m, p, log, args)
	case commands.RegisterChannelCommandName:
		commands.RegisterChannelCommand(toCtx, s, m, p, log)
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
