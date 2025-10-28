package servicebus

import (
	"context"
	"fmt"
	"wildgrowth/bot/internal/observability"

	"github.com/Azure/azure-sdk-for-go/sdk/messaging/azservicebus"
)

// Sender represents a service bus queue sender.
type Sender struct {
	sender *azservicebus.Sender
	logger observability.Logger
}

// NewSender creates a new service bus sender for the specified queue.
func NewSender(client *Client, queueName string) (*Sender, error) {
	sender, err := client.client.NewSender(queueName, nil)
	if err != nil {
		return nil, fmt.Errorf("failed to create queue sender: %w", err)
	}

	return &Sender{
		sender: sender,
		logger: client.logger,
	}, nil
}

func (sbs *Sender) Close(ctx context.Context) error {
	if sbs.sender != nil {
		return sbs.sender.Close(ctx)
	}

	return nil
}

// SendMessage sends a message to the specified queue.
func (sbs *Sender) SendMessage(ctx context.Context, m *azservicebus.Message) error {
	if err := sbs.sender.SendMessage(ctx, m, nil); err != nil {
		return fmt.Errorf("failed to send message to queue: %w", err)
	}

	return nil
}
