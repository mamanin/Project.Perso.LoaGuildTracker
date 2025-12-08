package notifications

import (
	"fmt"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/notifications/embeds"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

const (
	ErrorNotificationName = "Error"
)

// ErrorCode represents different types of error codes for notifications.
type ErrorCode int

const (
	_                          ErrorCode = iota
	InvalidArgument                      = 400000 // InvalidArgument indicates that the provided argument is invalid.
	UnauthorizedAccess                   = 401000 // UnauthorizedAccess indicates that access is unauthorized.
	GuildNotFound                        = 404001 // GuildNotFound indicates that the specified guild was not found.
	SharedCodeNotFound                   = 404002 // SharedCodeNotFound indicates that the provided shared code does not exist.
	ServerRegistrationConflict           = 409001 // ServerRegistrationConflict indicates a conflict in server registration.
	InternalServerError                  = 500000 // InternalServerError indicates that an unexpected error occurred on the server.
)

// ErrorPayload defines the structure for error notification payloads.
type ErrorPayload struct {
	ErrorCode ErrorCode `json:"ErrorCode"`
}

// String returns a string representation of the ErrorPayload.
func (p ErrorPayload) String() string {
	return fmt.Sprintf("ErrorPayload{ErrorCode: %d}", p.ErrorCode)
}

// ErrorNotification handles the error notification based on the provided error code.
func ErrorNotification(s *discordgo.Session, m *messaging.EventMessage[ErrorPayload], log observability.Logger) error {
	var embed *discordgo.MessageEmbed
	switch m.Payload.ErrorCode {
	case InvalidArgument:
		embed = embeds.NewEmbedError(embeds.BadRequestError, "")
	case UnauthorizedAccess:
		embed = embeds.NewEmbedError(embeds.UnauthorizedError, "")
	case GuildNotFound:
		embed = embeds.NewEmbedError(embeds.NotFoundError, "The specified guild was not found.")
	case SharedCodeNotFound:
		embed = embeds.NewEmbedError(embeds.NotFoundError, "The provided shared code does not exist. Check the code and try again.")
	case ServerRegistrationConflict:
		embed = embeds.NewEmbedError(embeds.ConflictError, "This server is already registered.")
	case InternalServerError:
		embed = embeds.NewEmbedError(embeds.InternalServerError, "")
	default: // Developer oversight
		embed = embeds.NewEmbedError(embeds.InternalServerError, fmt.Sprintf("Unknown error code (%d). Please contact support.", m.Payload.ErrorCode))
	}

	if _, err := s.ChannelMessageEditEmbed(m.DiscordMetadata.ChannelId, m.DiscordMetadata.MessageId, embed); err != nil {
		return fmt.Errorf("error sending embed for notification %s : %w", ErrorNotificationName, err)
	}

	log.Info("Completed notification '%s' with code '%d'", ErrorNotificationName, m.Payload.String())
	return nil
}
