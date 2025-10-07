package config

import (
	"context"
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

// Config holds the entire configuration for the application
type Config struct {
	Discord    DiscordConfig
	ServiceBus ServiceBusConfig
}

// DiscordConfig holds the configuration for Discord
type DiscordConfig struct {
	Token     string
	BotPrefix string
}

// ServiceBusConfig holds the configuration for Azure Service Bus
type ServiceBusConfig struct {
	Endpoint              string
	EventNotifyQueueName  string
	EventCommandQueueName string
}

// configField represents a configuration field names
type configField struct {
	key string
}

// Load loads configuration from environment variables and Azure App Configuration
func Load(ctx context.Context, credential *azure.IdentityCredentials) (*Config, error) {
	appConfigEndpoint := strings.TrimSpace(os.Getenv(AppConfigEndpointKey))
	if appConfigEndpoint == "" {
		return nil, fmt.Errorf("environment variable %s is required but not set", AppConfigEndpointKey)
	}

	configService, err := azure.NewConfigService(credential, appConfigEndpoint)
	if err != nil {
		return nil, fmt.Errorf("failed to create Azure App Configuration service: %w", err)
	}

	configMap, err := configService.GetConfigurationsByPrefix(ctx, AppConfigPrefix)
	if err != nil {
		return nil, fmt.Errorf("failed to retrieve configurations from Azure App Configuration: %w", err)
	}

	config, err := mapToConfig(configMap)
	if err != nil {
		return nil, fmt.Errorf("failed to parse configuration: %w", err)
	}

	return config, nil
}

// mapToConfig maps the configuration map to the Config struct
func mapToConfig(configMap map[string]string) (*Config, error) {
	discordConfig, err := mapToDiscordConfig(configMap)
	if err != nil {
		return nil, fmt.Errorf("failed to map Discord configuration: %w", err)
	}

	serviceBusConfig, err := mapToServiceBusConfig(configMap)
	if err != nil {
		return nil, fmt.Errorf("failed to map ServiceBus configuration: %w", err)
	}

	return &Config{
		Discord:    discordConfig,
		ServiceBus: serviceBusConfig,
	}, nil
}

// mapToDiscordConfig maps the Discord configuration from the config map
func mapToDiscordConfig(configMap map[string]string) (DiscordConfig, error) {
	fields := map[string]configField{
		"token":     {key: DiscordTokenKey},
		"botPrefix": {key: DiscordBotPrefixKey},
	}

	values, err := validateAndExtractFields(configMap, fields)
	if err != nil {
		return DiscordConfig{}, err
	}

	return DiscordConfig{
		Token:     values["token"],
		BotPrefix: values["botPrefix"],
	}, nil
}

// mapToServiceBusConfig maps the Service Bus configuration from the config map
func mapToServiceBusConfig(configMap map[string]string) (ServiceBusConfig, error) {
	fields := map[string]configField{
		"endpoint":              {key: ServiceBusEndpointKey},
		"eventNotifyQueueName":  {key: ServiceBusEventNotifyQueueNameKey},
		"eventCommandQueueName": {key: ServiceBusEventCommandQueueNameKey},
	}

	values, err := validateAndExtractFields(configMap, fields)
	if err != nil {
		return ServiceBusConfig{}, err
	}

	return ServiceBusConfig{
		Endpoint:              values["endpoint"],
		EventNotifyQueueName:  values["eventNotifyQueueName"],
		EventCommandQueueName: values["eventCommandQueueName"],
	}, nil
}

// validateAndExtractFields validates and extracts configuration values
func validateAndExtractFields(configMap map[string]string, fields map[string]configField) (map[string]string, error) {
	var validationErrors []error
	values := make(map[string]string)

	for fieldName, field := range fields {
		value, exists := configMap[field.key]

		if !exists || strings.TrimSpace(value) == "" {
			validationErrors = append(validationErrors,
				fmt.Errorf("missing or empty configuration key: %s", field.key))

			continue
		}

		values[fieldName] = value
	}

	if len(validationErrors) > 0 {
		return nil, errors.Join(validationErrors...)
	}

	return values, nil
}
