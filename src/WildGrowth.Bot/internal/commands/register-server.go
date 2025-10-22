package commands

import (
	"context"
	"fmt"
	"wildgrowth/bot/internal/azure/servicebus"
	"wildgrowth/bot/internal/commands/constants"
	"wildgrowth/bot/internal/commands/embeds"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
	"github.com/google/uuid"
)

const (
	RegisterServerCommandName = "register-server"
)

type RegisterServerPayload struct {
	SharedCode uuid.UUID `json:"SharedCode"`
}

func RegisterServerCommand(ctx context.Context, s *discordgo.Session, m *discordgo.MessageCreate, sbs *servicebus.Sender, log observability.Logger, args []string) {
	sharedCode, err := uuid.Parse(args[0])
	if err != nil {
		log.Info("Invalid command send by user: '%s'", m.Author.Username)

		_, err = s.ChannelMessageSendEmbed(m.ChannelID, newHelperMessage())
		if err != nil {
			log.Error(err, "Failed to send error message for %s: %v", embeds.BadRequestError, err)
		}
		return
	}

	ms, err := s.ChannelMessageSendEmbed(m.ChannelID, newInProgressMessage())
	if err != nil {
		log.Error(err, "Failed to send %s message: %v", RegisterServerCommandName, err)
	}

	if err = sbs.SendMessage(ctx, newCommandEvent(m, sharedCode, ms)); err != nil {
		log.Error(err, "Failed to send %s message to queue: %v", RegisterServerCommandName, err)

		_, err = s.ChannelMessageEditEmbed(m.ChannelID, ms.ID, embeds.NewEmbedError(embeds.InternalServerError, ""))
		if err != nil {
			log.Error(err, "Failed to update message to error for %s: %v", RegisterServerCommandName, err)
		}
		return
	}

	log.Info("Completed '%s' command from user: '%s'", RegisterServerCommandName, m.Author.Username)
}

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
			Value: "!register 00000000-0000-0000-0000-000000000000",
		},
	)
}

func newInProgressMessage() *discordgo.MessageEmbed {
	return &discordgo.MessageEmbed{
		Title: fmt.Sprintf("%s Server registration in progress...", constants.Emoji['⏳']),
		Color: 0x3498db,
	}
}

func newCommandEvent(m *discordgo.MessageCreate, sharedCode uuid.UUID, ms *discordgo.Message) *messaging.EventMessage[RegisterServerPayload] {
	return &messaging.EventMessage[RegisterServerPayload]{
		EventName: messaging.RegisterDiscordServerEventName,
		DiscordMetadata: messaging.DiscordMetadata{
			ServerId:  m.GuildID,
			ChannelId: m.ChannelID,
			MessageId: ms.ID,
		},
		UserMetadata: messaging.UserMetadata{
			UserName: m.Author.Username,
		},
		Payload: RegisterServerPayload{
			SharedCode: sharedCode,
		},
	}
}
