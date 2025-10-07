package commands

import (
	"fmt"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

// PingCommand responds with "Pong!" and mentions the user who invoked the command.
func PingCommand(s *discordgo.Session, m *discordgo.MessageCreate, log *observability.LogSink) {
	content := fmt.Sprintf("🏓 Pong! <@%s>", m.Author.ID)

	_, err := s.ChannelMessageSend(m.ChannelID, content)
	if err != nil {
		log.Error(err, "Failed to edit ping message: %v", err)
	}
}
