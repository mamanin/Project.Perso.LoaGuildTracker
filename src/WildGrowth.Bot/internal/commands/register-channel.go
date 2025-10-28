package commands

import (
	"context"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

const (
	RegisterChannelCommandName = "register-channel"
)

func RegisterChannelCommand(ctx context.Context, s *discordgo.Session, m *discordgo.MessageCreate, p *messaging.Publisher, log observability.Logger) {

}
