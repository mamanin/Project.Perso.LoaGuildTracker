package config

import (
	"errors"
	"fmt"
	"os"
	"strings"

	"wildgrowth/bot/internal/azure"
)

const (
	AppConfigEndpointKey = "AZURE_APP_CONFIG_ENDPOINT"
	AppConfigPrefix      = "Bot:"

	DiscordTokenKey     = "Discord:Token"
	DiscordBotPrefixKey = "Discord:BotPrefix"

	ServiceBusEndpointKey              = "ServiceBus:Endpoint"
	ServiceBusEventNotifyQueueNameKey  = "ServiceBus:EventNotifyQueueName"
	ServiceBusEventCommandQueueNameKey = "ServiceBus:EventCommandQueueName"
)

// Config holds the entire configuration for the application.
type Config struct {
	Discord    DiscordConfig
	ServiceBus ServiceBusConfig
}

// DiscordConfig holds the configuration for Discord.
type DiscordConfig struct {
	Token     string
	BotPrefix string
}

// ServiceBusConfig holds the configuration for Azure Service Bus.
type ServiceBusConfig struct {
	Endpoint              string
	EventNotifyQueueName  string
	EventCommandQueueName string
}

// configField represents a configuration field names.
type configField struct {
	key string
}

// Load loads configuration from environment variables and Azure App Configuration.
func Load(cred azure.IdentityCredentials) (*Config, error) {
	endpoint := strings.TrimSpace(os.Getenv(AppConfigEndpointKey))
	if endpoint == "" {
		return nil, fmt.Errorf("environment variable %s is required but not set", AppConfigEndpointKey)
	}

	s, err := azure.NewConfigService(cred, endpoint)
	if err != nil {
		return nil, fmt.Errorf("failed to create Azure App Configuration service: %w", err)
	}

	c, err := s.GetConfigByPrefix(AppConfigPrefix)
	if err != nil {
		return nil, fmt.Errorf("failed to retrieve configurations from Azure App Configuration: %w", err)
	}

	config, err := mapToConfig(c)
	if err != nil {
		return nil, fmt.Errorf("failed to parse configuration: %w", err)
	}

	return config, nil
}

// mapToConfig maps the configuration map to the Config struct.
func mapToConfig(c map[string]string) (*Config, error) {
	dc, err := mapToDiscordConfig(c)
	if err != nil {
		return nil, fmt.Errorf("failed to map Discord configuration: %w", err)
	}

	sbc, err := mapToServiceBusConfig(c)
	if err != nil {
		return nil, fmt.Errorf("failed to map ServiceBus configuration: %w", err)
	}

	return &Config{
		Discord:    dc,
		ServiceBus: sbc,
	}, nil
}

// mapToDiscordConfig maps the Discord configuration from the config map.
func mapToDiscordConfig(c map[string]string) (DiscordConfig, error) {
	cf := map[string]configField{
		"token":     {key: DiscordTokenKey},
		"botPrefix": {key: DiscordBotPrefixKey},
	}

	values, err := validateAndExtractFields(c, cf)
	if err != nil {
		return DiscordConfig{}, err
	}

	return DiscordConfig{
		Token:     values["token"],
		BotPrefix: values["botPrefix"],
	}, nil
}

// mapToServiceBusConfig maps the Service Bus configuration from the config map.
func mapToServiceBusConfig(c map[string]string) (ServiceBusConfig, error) {
	cf := map[string]configField{
		"endpoint":              {key: ServiceBusEndpointKey},
		"eventNotifyQueueName":  {key: ServiceBusEventNotifyQueueNameKey},
		"eventCommandQueueName": {key: ServiceBusEventCommandQueueNameKey},
	}

	values, err := validateAndExtractFields(c, cf)
	if err != nil {
		return ServiceBusConfig{}, err
	}

	return ServiceBusConfig{
		Endpoint:              values["endpoint"],
		EventNotifyQueueName:  values["eventNotifyQueueName"],
		EventCommandQueueName: values["eventCommandQueueName"],
	}, nil
}

// validateAndExtractFields validates and extracts configuration values.
func validateAndExtractFields(c map[string]string, cf map[string]configField) (map[string]string, error) {
	var validationErrors []error
	values := make(map[string]string, len(cf))

	for name, field := range cf {
		value, exists := c[field.key]

		if !exists || strings.TrimSpace(value) == "" {
			validationErrors = append(validationErrors,
				fmt.Errorf("missing or empty configuration key: %s", field.key))

			continue
		}

		values[name] = value
	}

	if len(validationErrors) > 0 {
		return nil, errors.Join(validationErrors...)
	}

	return values, nil
}
