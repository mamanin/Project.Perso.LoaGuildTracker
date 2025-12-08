package messaging

import (
	"context"
	"encoding/json"
	"fmt"
	"wildgrowth/bot/internal/azure/servicebus"

	"github.com/Azure/azure-sdk-for-go/sdk/messaging/azservicebus"
)

// Publisher is responsible for sending messages to the event command queue.
type Publisher struct {
	sender *servicebus.Sender
}

// NewPublisher creates a new Publisher for sending messages to the specified queue.
func NewPublisher(client *servicebus.Client, queueName string) (*Publisher, error) {
	s, err := servicebus.NewSender(client, queueName)
	if err != nil {
		return nil, fmt.Errorf("failed to create sender: %w", err)
	}

	return &Publisher{
		sender: s,
	}, nil
}

// Close closes the Publisher.
func (p *Publisher) Close(ctx context.Context) error {
	if p.sender != nil {
		return p.sender.Close(ctx)
	}

	return nil
}

// SendMessage sends a message to the event command queue.
func (p *Publisher) SendMessage(ctx context.Context, message EventNamer) error {
	c, err := json.Marshal(message)
	if err != nil {
		return fmt.Errorf("failed to marshal message to json: %w", err)
	}

	m := &azservicebus.Message{
		Body: c,
	}

	return p.sender.SendMessage(ctx, m)
}
