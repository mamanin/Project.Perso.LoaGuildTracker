package commands

import (
	"fmt"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

const (
	PingCommandName = "ping"
)

// PingCommand responds with "Pong!" and mentions the user who invoked the command.
func PingCommand(s *discordgo.Session, m *discordgo.MessageCreate, log observability.Logger) {
	content := fmt.Sprintf("%s Pong! <@%s>", messaging.Emoji['🏓'], m.Author.ID)

	_, err := s.ChannelMessageSend(m.ChannelID, content)
	if err != nil {
		log.Error(err, "Failed to send %s message: %v", PingCommandName, err)
	}

	log.Info("Completed '%s' command from user: '%s'", PingCommandName, m.Author.Username)
}
