package servicebus

import (
	"context"
	"fmt"
	"wildgrowth/bot/internal/azure"
	"wildgrowth/bot/internal/observability"

	"github.com/Azure/azure-sdk-for-go/sdk/messaging/azservicebus"
)

// Config holds the configuration for Azure Service Bus.
type Config struct {
	Endpoint              string
	EventNotifyQueueName  string
	EventCommandQueueName string
}

// Message represents a message to be sent to Azure Service Bus.
type Message interface{}

// Client provides methods to interact with Azure Service Bus.
type Client struct {
	client *azservicebus.Client
	logger observability.Logger
}

// NewClient creates a new Client instance with the provided credentials and configuration.
func NewClient(cred azure.IdentityCredentials, cfg Config, log observability.Logger) (*Client, error) {
	client, err := azservicebus.NewClient(cfg.Endpoint, cred, nil)
	if err != nil {
		return nil, fmt.Errorf("failed to create Service Bus client: %w", err)
	}

	return &Client{
		client: client,
		logger: log,
	}, nil
}

// Close closes the Service Bus client and releases resources.
func (sbs *Client) Close(ctx context.Context) error {
	if sbs.client != nil {
		return sbs.client.Close(ctx)
	}

	return nil
}
