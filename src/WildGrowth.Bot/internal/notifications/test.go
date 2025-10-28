package notifications

import (
	"fmt"
	"wildgrowth/bot/internal/commands/constants"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

const (
	TestNotificationName = "Test"
)

func TestNotification(s *discordgo.Session, m *messaging.MessageEnvelope, log observability.Logger) error {
	content := fmt.Sprintf("%s Fuck you! <@%s>", constants.Emoji['🖕'], m.UserMetadata.Id)

	if _, err := s.ChannelMessageSend(m.DiscordMetadata.ChannelId, content); err != nil {
		log.Error(err, "Failed to send %s message: %v", TestNotificationName, err)
	}

	log.Info("Completed '%s' command from user: '%s'", TestNotificationName, m.UserMetadata.Name)
	return nil
}
