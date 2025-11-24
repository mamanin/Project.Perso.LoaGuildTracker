package notifications

import (
	"fmt"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

const (
	ChannelRegisteredNotificationName = "DiscordChannelRegistrationCreated"
)

var (
	cr channelRegisteredHandler
)

// channelRegisteredHandler handles channel registered notifications.
type channelRegisteredHandler struct{}

// ChannelRegisteredNotification handle the channel registered notification and sends an informational message.
func ChannelRegisteredNotification(s *discordgo.Session, m *messaging.EventMessage[any], log observability.Logger) error {
	if _, err := s.ChannelMessageEditEmbed(m.DiscordMetadata.ChannelId, m.DiscordMetadata.MessageId, cr.newSuccessMessage()); err != nil {
		return fmt.Errorf("error sending embed for notification %s : %w", ChannelRegisteredNotificationName, err)
	}

	log.Info("Completed notification '%s'", ChannelRegisteredNotificationName)
	return nil
}

// newSuccessMessage creates an embed message indicating successful channel registration.
func (channelRegisteredHandler) newSuccessMessage() *discordgo.MessageEmbed {
	return &discordgo.MessageEmbed{
		Title: fmt.Sprintf("%s Channel registration completed", messaging.Emoji['✅']),
		Color: 0x3498db,
	}
}
