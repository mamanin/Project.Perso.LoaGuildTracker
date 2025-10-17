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
	RegisterCommandName = "register"
)

type RegisterEventPayload struct {
	SharedCode string `json:"shared_code"`
}

func RegisterCommand(ctx context.Context, s *discordgo.Session, m *discordgo.MessageCreate, sbs *servicebus.Sender, log observability.Logger, args []string) {
	sharedCode, err := uuid.Parse(args[0])
	if err != nil {
		log.Info("Invalid command send by user: '%s'", m.Author.Username)

		_, err = s.ChannelMessageSendEmbed(m.ChannelID, newRegisterHelperMessage())
		if err != nil {
			log.Error(err, "Failed to send error message for %s: %v", embeds.BadRequestError, err)
		}
		return
	}

	ms, err := s.ChannelMessageSendEmbed(m.ChannelID, newRegisterMessage())
	if err != nil {
		log.Error(err, "Failed to send %s message: %v", RegisterCommandName, err)
	}

	if err = sbs.SendMessage(ctx, newCommandEvent(m, sharedCode, ms)); err != nil {
		log.Error(err, "Failed to send %s message to queue: %v", RegisterCommandName, err)

		_, err = s.ChannelMessageEditEmbed(m.ChannelID, ms.ID, embeds.NewEmbedError(embeds.InternalServerError, nil))
		if err != nil {
			log.Error(err, "Failed to update message to error for %s: %v", RegisterCommandName, err)
		}
		return
	}

	log.Info("Completed '%s' command from user: '%s'", RegisterCommandName, m.Author.Username)
}

func newRegisterMessage() *discordgo.MessageEmbed {
	return &discordgo.MessageEmbed{
		Title: fmt.Sprintf("%s Server registration in progress...", constants.Emoji['⏳']),
		Color: 0x3498db,
	}
}

func newRegisterHelperMessage() *discordgo.MessageEmbed {
	desc := fmt.Sprintf("Invalid shared code format.")

	return embeds.NewEmbedError(
		embeds.BadRequestError,
		&desc,
		&discordgo.MessageEmbedField{
			Name:  fmt.Sprintf("%s Command usage :", constants.Emoji['📜']),
			Value: "The register command requires a valid shared code as an argument, it must be in UUID format.",
		},
		&discordgo.MessageEmbedField{
			Name:  fmt.Sprintf("%s Command example :", constants.Emoji['💡']),
			Value: "!register 00000000-0000-0000-0000-000000000000",
		},
	)
}

func newCommandEvent(m *discordgo.MessageCreate, sharedCode uuid.UUID, ms *discordgo.Message) *messaging.EventMessage[RegisterEventPayload] {
	return &messaging.EventMessage[RegisterEventPayload]{
		EventName: messaging.RegisterEventName,
		DiscordMetadata: messaging.DiscordMetadata{
			ServerId:  m.GuildID,
			ChannelId: m.ChannelID,
			MessageId: ms.ID,
		},
		UserMetadata: messaging.UserMetadata{
			UserName: m.Author.Username,
		},
		Payload: RegisterEventPayload{
			SharedCode: sharedCode.String(),
		},
	}
}
