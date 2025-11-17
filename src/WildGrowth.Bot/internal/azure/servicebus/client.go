package servicebus

import (
	"context"
	"fmt"
	"os"
	"strings"
	"wildgrowth/bot/internal/azure"
	"wildgrowth/bot/internal/observability"

	"github.com/Azure/azure-sdk-for-go/sdk/messaging/azservicebus"
)

const (
	LocalConnectionStringKey = "ConnectionStrings__wdglocalsbn"
)

// Config holds the configuration for Azure Service Bus.
type Config struct {
	Endpoint              string
	EventNotifyQueueName  string
	EventCommandQueueName string
}

// Client provides methods to interact with Azure Service Bus.
type Client struct {
	client *azservicebus.Client
	logger observability.Logger
}

// NewClient creates a new Client instance with the provided credentials and configuration.
func NewClient(cred azure.IdentityCredentials, cfg Config, log observability.Logger) (*Client, error) {
	client, err := azservicebus.NewClient(cfg.Endpoint, cred, nil)
	if err != nil {
		return nil, fmt.Errorf("failed to create service bus client: %w", err)
	}

	return &Client{
		client: client,
		logger: log,
	}, nil
}

// NewLocalClient creates a new Client instance using a local connection string from environment variables.
func NewLocalClient(log observability.Logger) (*Client, error) {
	cs := strings.TrimSpace(os.Getenv(LocalConnectionStringKey))
	if cs == "" {
		return nil, fmt.Errorf("environment variable %s is required but not set", LocalConnectionStringKey)
	}

	client, err := azservicebus.NewClientFromConnectionString(cs, nil)
	if err != nil {
		return nil, fmt.Errorf("failed to create service bus client: %w", err)
	}

	return &Client{
		client: client,
		logger: log,
	}, nil
}

// Close closes the Service Bus client and releases resources.
func (sbc *Client) Close(ctx context.Context) error {
	if sbc.client != nil {
		return sbc.client.Close(ctx)
	}

	return nil
}
