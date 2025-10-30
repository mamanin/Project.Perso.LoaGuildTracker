package commands

import (
	"context"
	"fmt"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/messaging/constants"
	"wildgrowth/bot/internal/messaging/embeds"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
	"github.com/google/uuid"
)

const (
	RegisterServerCommandName = "register-server"
)

// RegisterServerPayload defines the payload for the register server command.
type RegisterServerPayload struct {
	SharedCode uuid.UUID `json:"SharedCode"`
}

// RegisterServerCommand handles the registration of a server using a shared code.
func RegisterServerCommand(ctx context.Context, s *discordgo.Session, m *discordgo.MessageCreate, p *messaging.Publisher, log observability.Logger, args []string) {
	sharedCode, err := uuid.Parse(args[0])
	if err != nil || sharedCode == uuid.Nil {
		log.Info("Invalid command send by user: '%s'", m.Author.Username)

		if _, err = s.ChannelMessageSendEmbed(m.ChannelID, newHelperMessage()); err != nil {
			log.Error(err, "Failed to send error message for %s: %v", embeds.BadRequestError, err)
		}
		return
	}

	ms, err := s.ChannelMessageSendEmbed(m.ChannelID, newInProgressMessage())
	if err != nil {
		log.Error(err, "Failed to send %s message: %v", RegisterServerCommandName, err)
	}

	if err = p.SendMessage(ctx, newCommandEvent(m, sharedCode, ms)); err != nil {
		log.Error(err, "Failed to send %s message to queue: %v", RegisterServerCommandName, err)

		if _, err = s.ChannelMessageEditEmbed(m.ChannelID, ms.ID, embeds.NewEmbedError(embeds.InternalServerError, "")); err != nil {
			log.Error(err, "Failed to update message to error for %s: %v", RegisterServerCommandName, err)
		}
		return
	}

	log.Info("Completed '%s' command from user: '%s'", RegisterServerCommandName, m.Author.Username)
}

// newHelperMessage creates an embed message to help users with the correct command usage.
func newHelperMessage() *discordgo.MessageEmbed {
	return embeds.NewEmbedError(
		embeds.BadRequestError,
		fmt.Sprintf("!%s <shared-code>", RegisterServerCommandName),
		&discordgo.MessageEmbedField{
			Name:  fmt.Sprintf("%s Command usage :", constants.Emoji['📜']),
			Value: fmt.Sprintf("The %s command requires a valid shared code as an argument, it must be in UUID format.", RegisterServerCommandName),
		},
		&discordgo.MessageEmbedField{
			Name:  fmt.Sprintf("%s Command example :", constants.Emoji['💡']),
			Value: fmt.Sprintf("!%s %s", RegisterServerCommandName, uuid.Nil),
		},
	)
}

// newInProgressMessage creates an embed message indicating that the server registration is in progress.
func newInProgressMessage() *discordgo.MessageEmbed {
	return &discordgo.MessageEmbed{
		Title: fmt.Sprintf("%s Server registration in progress...", constants.Emoji['⏳']),
		Color: 0x3498db,
	}
}

// newCommandEvent constructs a new event message for registering a server.
func newCommandEvent(m *discordgo.MessageCreate, sharedCode uuid.UUID, ms *discordgo.Message) *messaging.EventMessage[RegisterServerPayload] {
	return &messaging.EventMessage[RegisterServerPayload]{
		MessageEnvelope: messaging.MessageEnvelope{
			EventName: constants.RegisterDiscordServerEventName,
			DiscordMetadata: messaging.DiscordMetadata{
				ServerId:  m.GuildID,
				ChannelId: m.ChannelID,
				MessageId: ms.ID,
			},
			UserMetadata: messaging.UserMetadata{
				Id:   m.Author.ID,
				Name: m.Author.Username,
			},
		},
		Payload: RegisterServerPayload{
			SharedCode: sharedCode,
		},
	}
}
