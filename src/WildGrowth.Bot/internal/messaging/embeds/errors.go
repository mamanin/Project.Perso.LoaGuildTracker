package embeds

import (
	"fmt"
	"wildgrowth/bot/internal/messaging/constants"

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
	InternalServerError                  // 500 Internal Server Error
)

// ErrorMessagePayload defines the structure for error message details.
type ErrorMessagePayload struct {
	Title string
	Emoji string
	Color int
	Desc  string
}

// errorPayloads maps ErrorMessageType to their corresponding payloads.
var errorPayloads = map[ErrorMessageType]ErrorMessagePayload{
	BadRequestError: {
		Title: "Bad Request",
		Emoji: constants.Emoji['🔗'],
		Color: 0xa84300,
		Desc:  "The command was malformed. Check your input and try again.",
	},
	UnauthorizedError: {
		Title: "Unauthorized",
		Emoji: constants.Emoji['🔒'],
		Color: 0xed4245,
		Desc:  "You need to have an registered account to perform this action.",
	},
	ForbiddenError: {
		Title: "Forbidden",
		Emoji: constants.Emoji['🛑'],
		Color: 0xed4245,
		Desc:  "You do not have permission to perform this action.",
	},
	NotFoundError: {
		Title: "Not Found",
		Emoji: constants.Emoji['❓'],
		Color: 0xed4245,
		Desc:  "The requested resource could not be found.",
	},
	InternalServerError: {
		Title: "Internal Server Error",
		Emoji: constants.Emoji['💥'],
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
