package handlers

import (
	"fmt"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/notifications"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

// HandleNotification handles event notifications.
func HandleNotification(s *discordgo.Session, m *messaging.MessageEnvelope, log observability.Logger) error {
	log.Info("Received event notification: %s", m.Name())

	switch m.Name() {
	case notifications.TestNotificationName:
		return notifications.TestNotification(s, m, log)
	default:
		return fmt.Errorf("unknown notification name: %s", m.Name())
	}
}
