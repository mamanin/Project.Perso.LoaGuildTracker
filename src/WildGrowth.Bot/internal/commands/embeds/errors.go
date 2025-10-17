package embeds

import (
	"fmt"
	"wildgrowth/bot/internal/commands/constants"
	"wildgrowth/bot/internal/messaging"

	"github.com/bwmarrin/discordgo"
)

// ErrorMessageType represents different types of error messages.
type ErrorMessageType int

const (
	_                   ErrorMessageType = iota
	BadRequestError                      // 400 Bad Request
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
		Color: 0xffa500,
		Desc:  messaging.BadRequestErrorDefaultMessage,
	},
	ForbiddenError: {
		Title: "Forbidden",
		Emoji: constants.Emoji['🔒'],
		Color: 0xff4500,
		Desc:  messaging.ForbiddenErrorDefaultMessage,
	},
	NotFoundError: {
		Title: "Not Found",
		Emoji: constants.Emoji['❓'],
		Color: 0xffd700,
		Desc:  messaging.NotFoundErrorDefaultMessage,
	},
	InternalServerError: {
		Title: "Internal Server Error",
		Emoji: constants.Emoji['💥'],
		Color: 0xed4245,
		Desc:  messaging.InternalServerErrorDefaultMessage,
	},
}

// NewEmbedError creates a standardized error embed message for Discord.
func NewEmbedError(e ErrorMessageType, desc *string, fields ...*discordgo.MessageEmbedField) *discordgo.MessageEmbed {
	if desc == nil {
		epd := errorPayloads[e].Desc
		desc = &epd
	}

	return &discordgo.MessageEmbed{
		Title:       fmt.Sprintf("%s %s", errorPayloads[e].Emoji, errorPayloads[e].Title),
		Description: *desc,
		Color:       0xed4245,
		Fields:      fields,
	}
}
