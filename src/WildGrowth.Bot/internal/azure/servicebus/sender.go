package servicebus

import (
	"context"
	"encoding/json"
	"fmt"
	"wildgrowth/bot/internal/messaging"
	"wildgrowth/bot/internal/observability"

	"github.com/Azure/azure-sdk-for-go/sdk/messaging/azservicebus"
)

type Sender struct {
	sender *azservicebus.Sender
	logger observability.Logger
}

func NewSender(client *Client, queueName string) (*Sender, error) {
	sender, err := client.client.NewSender(queueName, nil)
	if err != nil {
		return nil, fmt.Errorf("failed to create Service Bus client: %w", err)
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

// SendMessage sends a message to the event command queue.
func (sbs *Sender) SendMessage(ctx context.Context, message messaging.Event) error {
	c, err := json.Marshal(message)
	if err != nil {
		return fmt.Errorf("failed to marshal message to JSON: %w", err)
	}

	return sendMessage(ctx, sbs.sender, c)
}

// sendMessage sends a message to the specified queue.
func sendMessage(ctx context.Context, sender *azservicebus.Sender, content []byte) error {
	m := &azservicebus.Message{
		Body: content,
	}

	if err := sender.SendMessage(ctx, m, nil); err != nil {
		return fmt.Errorf("failed to send message to queue: %w", err)
	}

	return nil
}
