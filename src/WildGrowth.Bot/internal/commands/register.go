package commands

import (
	"context"
	"fmt"
	"wildgrowth/bot/internal/azure/servicebus"
	"wildgrowth/bot/internal/constants"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

const (
	RegisterCommandName = "register"
	RegisterEventName   = "RegisterServer"
)

type RegisterEventPayload struct {
	SharedKey string `json:"shared_key"`
}

func RegisterCommand(ctx context.Context, s *discordgo.Session, m *discordgo.MessageCreate, sbs *servicebus.Sender, log observability.Logger, args []string) {
	// TODO: Validate args
	embed := &discordgo.MessageEmbed{
		Title: fmt.Sprintf("%s Server registration in progress...", constants.Emoji['⏳']),
		Color: 0x3498db,
		Fields: []*discordgo.MessageEmbedField{
			{
				Name:  fmt.Sprintf("%s Shared key", constants.Emoji['🔑']),
				Value: args[0],
			},
		},
		Footer: &discordgo.MessageEmbedFooter{
			Text:    fmt.Sprintf("Demandé par %s", m.Author.Username),
			IconURL: m.Author.AvatarURL(""),
		},
	}

	ms, err := s.ChannelMessageSendEmbed(m.ChannelID, embed)
	if err != nil {
		log.Error(err, "Failed to send %s message: %v", RegisterCommandName, err)
	}

	event := &messaging.EventMessage[RegisterEventPayload]{
		EventName: RegisterEventName,
		DiscordMetadata: messaging.DiscordMetadata{
			ServerId:  m.GuildID,
			ChannelId: m.ChannelID,
			MessageId: ms.ID,
		},
		UserMetadata: messaging.UserMetadata{
			UserName: m.Author.Username,
		},
		Payload: RegisterEventPayload{
			SharedKey: args[0],
		},
	}

	if err := sbs.SendMessage(ctx, event); err != nil {
		// TODO: update message to error
		log.Error(err, "Failed to send %s message to queue: %v", RegisterCommandName, err)
	}

	log.Info("Completed '%s' command from user: '%s'", RegisterCommandName, m.Author.Username)
}
