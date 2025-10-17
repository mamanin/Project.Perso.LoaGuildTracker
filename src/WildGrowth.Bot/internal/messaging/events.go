package messaging

// Event is the base interface for all events
type Event interface {
	Type() string
}

// EventMessage is a generic event message structure
type EventMessage[T any] struct {
	EventName       string          `json:"event_name"`
	DiscordMetadata DiscordMetadata `json:"discord_metadata"`
	UserMetadata    UserMetadata    `json:"user_metadata"`
	Payload         T               `json:"payload"`
}

// DiscordMetadata holds metadata about the Discord context
type DiscordMetadata struct {
	ServerId  string `json:"server_id"`
	ChannelId string `json:"channel_id"`
	MessageId string `json:"message_id,omitempty"`
}

// UserMetadata holds metadata about the user
type UserMetadata struct {
	UserName string `json:"user_name"`
}

// Type returns the event type
func (e EventMessage[T]) Type() string {
	return e.EventName
}
