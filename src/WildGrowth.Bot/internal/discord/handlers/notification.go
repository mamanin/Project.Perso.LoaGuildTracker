package handlers

import (
	"fmt"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/notifications"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

// HandleNotification handles event notifications.
func HandleNotification(s *discordgo.Session, e *messaging.EventMessage[any], log observability.Logger) error {
	log.Info("Received notification '%s'", e.Name())

	switch e.Name() {
	case notifications.ServerRegisteredNotificationName:
		return handleTypedNotification(e, func(m *messaging.EventMessage[notifications.ServerRegisteredPayload]) error {
			return notifications.ServerRegisteredNotification(s, m, log)
		})
	case notifications.ChannelRegisteredNotificationName:
		return handleTypedNotification(e, func(m *messaging.EventMessage[any]) error {
			return notifications.ChannelRegisteredNotification(s, m, log)
		})
	case notifications.ErrorNotificationName:
		return handleTypedNotification(e, func(m *messaging.EventMessage[notifications.ErrorPayload]) error {
			return notifications.ErrorNotification(s, m, log)
		})
	default:
		return fmt.Errorf("unknown notification name: %s", e.Name())
	}
}

// handleTypedNotification casts the payload of the event message to the specified type.
func handleTypedNotification[T any](e *messaging.EventMessage[any], handler func(m *messaging.EventMessage[T]) error) error {
	m, ok := messaging.WithTypedPayload[T](e)
	if !ok {
		return fmt.Errorf("failed to cast payload for notification %s", e.Name())
	}

	return handler(m)
}
