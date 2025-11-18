package main

import (
	"errors"
	"fmt"
	"os"
	"strings"
	"wildgrowth/bot/internal/discord"

	"wildgrowth/bot/internal/azure"
	"wildgrowth/bot/internal/azure/servicebus"
)

const (
	EnvironmentKey       = "Environment"
	AppConfigEndpointKey = "AZURE_APP_CONFIG_ENDPOINT"
	AppConfigPrefix      = "Bot:"

	DiscordTokenKey  = "Discord:Token"
	DiscordPrefixKey = "Discord:Prefix"

	ServiceBusEndpointKey              = "ServiceBus:Endpoint"
	ServiceBusEventNotifyQueueNameKey  = "ServiceBus:EventNotifyQueueName"
	ServiceBusEventCommandQueueNameKey = "ServiceBus:EventCommandQueueName"

	DevDiscordPrefixKey = "DISCORD_PREFIX"
)

// Config holds the entire configuration for the application.
type Config struct {
	Environment string
	Bot         discord.Config
	ServiceBus  servicebus.Config
}

// configField represents a configuration field names.
type configField struct {
	key string
}

// LoadConfig loads configuration from environment variables and azure app configuration.
func LoadConfig(cred azure.IdentityCredentials) (*Config, error) {
	endpoint := strings.TrimSpace(os.Getenv(AppConfigEndpointKey))
	if endpoint == "" {
		return nil, fmt.Errorf("environment variable %s is required but not set", AppConfigEndpointKey)
	}

	s, err := azure.NewConfigService(cred, endpoint)
	if err != nil {
		return nil, fmt.Errorf("failed to create azure app configuration service: %w", err)
	}

	c, err := s.GetConfigByPrefix(AppConfigPrefix)
	if err != nil {
		return nil, fmt.Errorf("failed to retrieve configurations from azure app configuration: %w", err)
	}

	config, err := mapToConfig(strings.TrimSpace(os.Getenv(EnvironmentKey)), c)
	if err != nil {
		return nil, fmt.Errorf("failed to parse configuration: %w", err)
	}

	if config.HasAspireHost() {
		config.overrideConfig()
	}

	return config, nil
}

// mapToConfig maps the configuration map to the Config struct.
func mapToConfig(env string, c map[string]string) (*Config, error) {
	dc, err := mapToDiscordConfig(c)
	if err != nil {
		return nil, fmt.Errorf("failed to map discord configuration: %w", err)
	}

	sbc, err := mapToServiceBusConfig(c)
	if err != nil {
		return nil, fmt.Errorf("failed to map service bus configuration: %w", err)
	}

	return &Config{
		Environment: env,
		Bot:         dc,
		ServiceBus:  sbc,
	}, nil
}

// mapToDiscordConfig maps the Discord configuration from the config map.
func mapToDiscordConfig(c map[string]string) (discord.Config, error) {
	cf := map[string]configField{
		"token":  {key: DiscordTokenKey},
		"prefix": {key: DiscordPrefixKey},
	}

	values, err := validateAndExtractFields(c, cf)
	if err != nil {
		return discord.Config{}, err
	}

	return discord.Config{
		Token:  values["token"],
		Prefix: values["prefix"],
	}, nil
}

// mapToServiceBusConfig maps the Service Bus configuration from the config map.
func mapToServiceBusConfig(c map[string]string) (servicebus.Config, error) {
	cf := map[string]configField{
		"endpoint":              {key: ServiceBusEndpointKey},
		"eventNotifyQueueName":  {key: ServiceBusEventNotifyQueueNameKey},
		"eventCommandQueueName": {key: ServiceBusEventCommandQueueNameKey},
	}

	values, err := validateAndExtractFields(c, cf)
	if err != nil {
		return servicebus.Config{}, err
	}

	return servicebus.Config{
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

// overrideConfig overrides certain configuration values for development environment.
func (c *Config) overrideConfig() {
	devPrefix := strings.TrimSpace(os.Getenv(DevDiscordPrefixKey))
	if devPrefix != "" {
		c.Bot.Prefix = devPrefix
	}
}

// HasAspireHost checks if the configuration is set for Aspire environment.
func (c *Config) HasAspireHost() bool {
	return strings.EqualFold(c.Environment, "Aspire")
}
