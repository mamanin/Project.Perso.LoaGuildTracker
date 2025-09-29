package commands

import (
    "fmt"
    "wildgrowth/bot/pkg/logger"

    "github.com/bwmarrin/discordgo"
)

// PingCommand responds with "Pong!" and mentions the user who invoked the command.
func PingCommand(s *discordgo.Session, m *discordgo.MessageCreate, logger *logger.Logger) {
    content := fmt.Sprintf("🏓 Pong! <@%s>", m.Author.ID)

    _, err := s.ChannelMessageSend(m.ChannelID, content)
    if err != nil {
        logger.Error("Failed to edit ping message: %v", err)
    }
}
