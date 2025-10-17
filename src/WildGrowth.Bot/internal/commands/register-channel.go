package commands

import (
	"context"
	"wildgrowth/bot/internal/azure/servicebus"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

const (
	RegisterChannelCommandName = "register-channel"
)

func RegisterChannelCommand(ctx context.Context, s *discordgo.Session, m *discordgo.MessageCreate, sbs *servicebus.Sender, log observability.Logger) {

}
