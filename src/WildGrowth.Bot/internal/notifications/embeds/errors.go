package embeds

import (
	"fmt"
	"wildgrowth/bot/internal/messaging"

	"github.com/bwmarrin/discordgo"
)

// ErrorMessageType represents different types of error messages.
type ErrorMessageType int

const (
	_                   ErrorMessageType = iota
	BadRequestError                      // 400 Bad Request
	UnauthorizedError                    // 401 Unauthorized
	ForbiddenError                       // 403 Forbidden
	NotFoundError                        // 404 Not Found
	ConflictError                        // 409 Conflict
	InternalServerError                  // 500 Internal Server Error
)

// ErrorMessagePayload defines the structure for error message details.
type ErrorMessagePayload struct {
	Title string
	Emoji string
	Color int
	Desc  string
}

// String returns a string representation of the ErrorMessagePayload.
func (e ErrorMessagePayload) String() string {
	return fmt.Sprintf("ErrorMessagePayload{Title: %s, Emoji: %s, Color: %d, Desc: %s}", e.Title, e.Emoji, e.Color, e.Desc)
}

// errorPayloads maps ErrorMessageType to their corresponding payloads.
var errorPayloads = map[ErrorMessageType]ErrorMessagePayload{
	BadRequestError: {
		Title: "Bad Request",
		Emoji: messaging.Emoji['🔗'],
		Color: 0xa84300,
		Desc:  "The command was malformed, check your input and try again.",
	},
	UnauthorizedError: {
		Title: "Unauthorized",
		Emoji: messaging.Emoji['🔒'],
		Color: 0xed4245,
		Desc:  "You need to have an registered account to perform this action.",
	},
	ForbiddenError: {
		Title: "Forbidden",
		Emoji: messaging.Emoji['🛑'],
		Color: 0xed4245,
		Desc:  "You do not have permission to perform this action.",
	},
	NotFoundError: {
		Title: "Not Found",
		Emoji: messaging.Emoji['❓'],
		Color: 0xed4245,
		Desc:  "The requested resource could not be found.",
	},
	ConflictError: {
		Title: "Conflict",
		Emoji: messaging.Emoji['🥈'],
		Color: 0xed4245,
		Desc:  "The request could not be completed due to a conflict with the current state of the resource.",
	},
	InternalServerError: {
		Title: "Internal Server Error",
		Emoji: messaging.Emoji['💥'],
		Color: 0x992d22,
		Desc:  "An internal error occurred while processing your command. Please try again later.",
	},
}

// NewEmbedError creates a standardized error embed message for discord.
func NewEmbedError(e ErrorMessageType, desc string, fields ...*discordgo.MessageEmbedField) *discordgo.MessageEmbed {
	if desc == "" {
		desc = errorPayloads[e].Desc
	}

	return &discordgo.MessageEmbed{
		Title:       fmt.Sprintf("%s %s", errorPayloads[e].Emoji, errorPayloads[e].Title),
		Description: desc,
		Color:       errorPayloads[e].Color,
		Fields:      fields,
	}
}
