package commands

import (
	"context"
	"fmt"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/notifications/embeds"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

const (
	RegisterChannelCommandName = "register-channel"
)

var (
	rc registerChannelHandler
)

// registerChannelHandler handles the registration of a Discord channel.
type registerChannelHandler struct{}

func RegisterChannelCommand(ctx context.Context, s *discordgo.Session, m *discordgo.MessageCreate, p *messaging.Publisher, log observability.Logger) {
	ms, err := s.ChannelMessageSendEmbed(m.ChannelID, rc.newInProgressMessage())
	if err != nil {
		log.Error(err, "Failed to send %s message: %v", RegisterChannelCommandName, err)
	}

	if err = p.SendMessage(ctx, rc.newCommandEvent(m, ms)); err != nil {
		log.Error(err, "Failed to send %s message to queue: %v", RegisterChannelCommandName, err)

		if _, err = s.ChannelMessageEditEmbed(m.ChannelID, ms.ID, embeds.NewEmbedError(embeds.InternalServerError, "")); err != nil {
			log.Error(err, "Failed to update message to error for %s: %v", RegisterChannelCommandName, err)
		}
		return
	}

	log.Info("Completed '%s' command from user: '%s'", RegisterChannelCommandName, m.Author.Username)
}

// newInProgressMessage creates an embed message indicating that the server registration is in progress.
func (registerChannelHandler) newInProgressMessage() *discordgo.MessageEmbed {
	return &discordgo.MessageEmbed{
		Title: fmt.Sprintf("%s Channel registration in progress...", messaging.Emoji['⏳']),
		Color: 0x3498db,
	}
}

// newCommandEvent constructs a new event message for registering a server.
func (registerChannelHandler) newCommandEvent(m *discordgo.MessageCreate, ms *discordgo.Message) *messaging.EventMessage[any] {
	return &messaging.EventMessage[any]{
		MessageEnvelope: messaging.MessageEnvelope{
			EventName: messaging.RegisterDiscordChannelEventName,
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
	}
}
