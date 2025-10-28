package messaging

// Event is the base interface for all events
type Event interface {
	Name() string
}

type MessageEnvelope struct {
	EventName       string          `json:"EventName"`
	DiscordMetadata DiscordMetadata `json:"DiscordMetadata"`
	UserMetadata    UserMetadata    `json:"UserMetadata"`
}

// EventMessage is a generic event message structure
type EventMessage[T interface{}] struct {
	MessageEnvelope

	Payload T `json:"Payload"`
}

// Name returns the event name
func (e MessageEnvelope) Name() string {
	return e.EventName
}

// DiscordMetadata holds metadata about the discord context
type DiscordMetadata struct {
	ServerId  string `json:"ServerId"`
	ChannelId string `json:"ChannelId"`
	MessageId string `json:"MessageId,omitempty"`
}

// UserMetadata holds metadata about the user
type UserMetadata struct {
	Id   string `json:"Id"`
	Name string `json:"Name"`
}
