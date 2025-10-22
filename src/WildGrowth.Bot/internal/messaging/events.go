package messaging

// Event is the base interface for all events
type Event interface {
	Type() string
}

// EventMessage is a generic event message structure
type EventMessage[T interface{}] struct {
	EventName       string          `json:"EventName"`
	DiscordMetadata DiscordMetadata `json:"DiscordMetadata"`
	UserMetadata    UserMetadata    `json:"UserMetadata"`
	Payload         T               `json:"Payload"`
}

// Type returns the event type
func (e EventMessage[T]) Type() string {
	return e.EventName
}

// DiscordMetadata holds metadata about the Discord context
type DiscordMetadata struct {
	ServerId  string `json:"ServerId"`
	ChannelId string `json:"ChannelId"`
	MessageId string `json:"MessageId,omitempty"`
}

// UserMetadata holds metadata about the user
type UserMetadata struct {
	UserName string `json:"UserName"`
}
