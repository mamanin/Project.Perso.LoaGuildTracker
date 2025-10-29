package notifications

import (
	"fmt"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/messaging/embeds"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

const (
	ErrorNotificationName = "Error"
)

// ErrorCode represents different types of error codes for notifications.
type ErrorCode int

const (
	_                   ErrorCode = iota
	InvalidArgument               = 400000 // InvalidArgument indicates that the provided argument is invalid.
	GuildNotFound                 = 404001 // GuildNotFound indicates that the specified guild was not found.
	SharedCodeNotFound            = 404002 // SharedCodeNotFound indicates that the provided shared code does not exist.
	InternalServerError           = 500000 // InternalServerError indicates that an unexpected error occurred on the server.
)

// ErrorPayload defines the structure for error notification payloads.
type ErrorPayload struct {
	ErrorCode ErrorCode `json:"ErrorCode"`
}

// ErrorNotification sends an error notification to the specified Discord channel/message.
func ErrorNotification(s *discordgo.Session, m *messaging.EventMessage[ErrorPayload], log observability.Logger) error {
	var embed *discordgo.MessageEmbed
	switch m.Payload.ErrorCode {
	case InvalidArgument:
		embed = embeds.NewEmbedError(embeds.BadRequestError, "")
	case GuildNotFound:
		embed = embeds.NewEmbedError(embeds.NotFoundError, "The specified guild was not found.")
	case SharedCodeNotFound:
		embed = embeds.NewEmbedError(embeds.NotFoundError, "The provided shared code does not exist. Check the code and try again.")
	case InternalServerError:
		embed = embeds.NewEmbedError(embeds.InternalServerError, "")
	default: // Developer oversight
		embed = embeds.NewEmbedError(embeds.InternalServerError, "Unknown error code. Please contact support.")
	}

	if _, err := s.ChannelMessageEditEmbed(m.DiscordMetadata.ChannelId, m.DiscordMetadata.MessageId, embed); err != nil {
		return fmt.Errorf("error sending embed for notification %s : %w", ErrorNotificationName, err)
	}

	log.Info("Completed notification '%s'", ErrorNotificationName)
	return nil
}
