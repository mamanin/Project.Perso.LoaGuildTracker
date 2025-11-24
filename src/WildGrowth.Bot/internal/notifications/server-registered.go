package notifications

import (
	"fmt"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

const (
	ServerRegisteredNotificationName = "DiscordServerRegistrationCreated"
)

var (
	sr serverRegisteredHandler
)

// serverRegisteredHandler handles server registered notifications.
type serverRegisteredHandler struct{}

// ServerRegisteredPayload defines the structure for server registered notification payloads.
type ServerRegisteredPayload struct {
	GuildName string `json:"GuildName"`
}

// ServerRegisteredNotification handle the server registered notification and sends an informational message.
func ServerRegisteredNotification(s *discordgo.Session, m *messaging.EventMessage[ServerRegisteredPayload], log observability.Logger) error {
	if _, err := s.ChannelMessageEditEmbed(m.DiscordMetadata.ChannelId, m.DiscordMetadata.MessageId, sr.newSuccessMessage(m)); err != nil {
		return fmt.Errorf("error sending embed for notification %s : %w", ServerRegisteredNotificationName, err)
	}

	log.Info("Completed notification '%s'", ServerRegisteredNotificationName)
	return nil
}

// newSuccessMessage creates an embed message indicating successful server registration.
func (serverRegisteredHandler) newSuccessMessage(m *messaging.EventMessage[ServerRegisteredPayload]) *discordgo.MessageEmbed {
	return &discordgo.MessageEmbed{
		Title:       fmt.Sprintf("%s Server registration completed", messaging.Emoji['✅']),
		Description: fmt.Sprintf("The server **%s** has been successfully registered!", m.Payload.GuildName),
		Color:       0x3498db,
	}
}
