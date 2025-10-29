package messaging

import (
	"encoding/json"
)

// Event is the base interface for all events.
type Event interface {
	Name() string
}

// MessageEnvelope is the base structure for all event messages.
type MessageEnvelope struct {
	EventName       string          `json:"EventName"`
	DiscordMetadata DiscordMetadata `json:"DiscordMetadata"`
	UserMetadata    UserMetadata    `json:"UserMetadata"`
}

// EventMessage is a generic event message structure.
type EventMessage[T any] struct {
	MessageEnvelope

	Payload T `json:"Payload"`
}

// Name returns the event name.
func (e MessageEnvelope) Name() string {
	return e.EventName
}

// DiscordMetadata holds metadata about the discord context.
type DiscordMetadata struct {
	ServerId  string `json:"ServerId"`
	ChannelId string `json:"ChannelId"`
	MessageId string `json:"MessageId,omitempty"`
}

// UserMetadata holds metadata about the user.
type UserMetadata struct {
	Id   string `json:"Id"`
	Name string `json:"Name"`
}

// WithTypedPayload attempts to cast the payload of an EventMessage to the specified type T.
func WithTypedPayload[T any](e *EventMessage[any]) (*EventMessage[T], bool) {
	eBytes, err := json.Marshal(e)
	if err != nil {
		return nil, false
	}

	var ec EventMessage[T]
	if err := json.Unmarshal(eBytes, &ec); err != nil {
		return nil, false
	}

	return &ec, true
}
