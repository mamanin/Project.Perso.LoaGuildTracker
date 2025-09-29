package azure

import (
	"context"
	"fmt"
	"strings"
	"time"

	"github.com/Azure/azure-sdk-for-go/sdk/azidentity"
	"github.com/Azure/azure-sdk-for-go/sdk/data/azappconfig"
)

// ConfigService provides methods to interact with Azure App Configuration
type ConfigService struct {
	client          *azappconfig.Client
	keyVaultService *KeyVaultService
}

// NewConfigService creates a new instance of ConfigService
func NewConfigService(credentials *azidentity.DefaultAzureCredential, endpoint string) (*ConfigService, error) {
	client, err := azappconfig.NewClient(endpoint, credentials, nil)
	if err != nil {
		return nil, fmt.Errorf("failed to create App Configuration client: %w", err)
	}

	keyVaultService := NewKeyVaultService(credentials)

	return &ConfigService{
		client:          client,
		keyVaultService: keyVaultService,
	}, nil
}

func (cs *ConfigService) GetConfigurationsByPrefix(ctx context.Context, prefix string) (map[string]string, error) {
	timeoutCtx, cancel := context.WithTimeout(ctx, 10*time.Second)
	defer cancel()

	keyFilter := prefix + "*"
	selector := azappconfig.SettingSelector{
		KeyFilter: &keyFilter,
	}

	results := make(map[string]string)
	pager := cs.client.NewListSettingsPager(selector, nil)

	for pager.More() {
		page, err := pager.NextPage(timeoutCtx)
		if err != nil {
			return nil, fmt.Errorf("failed to get configurations with prefix '%s': %w", prefix, err)
		}

		if err := cs.processSettingsPage(ctx, page.Settings, prefix, results); err != nil {
			return nil, err
		}
	}

	return results, nil
}

// processSettingsPage processes a page of settings and adds them to the results map
func (cs *ConfigService) processSettingsPage(ctx context.Context, settings []azappconfig.Setting, prefix string, results map[string]string) error {
	for _, setting := range settings {
		if err := cs.processSingleSetting(ctx, setting, prefix, results); err != nil {
			return err
		}
	}
	return nil
}

// processSingleSetting processes a single setting and adds it to the results map
func (cs *ConfigService) processSingleSetting(ctx context.Context, setting azappconfig.Setting, prefix string, results map[string]string) error {
	if setting.Key == nil || setting.Value == nil {
		return nil
	}

	key := strings.TrimPrefix(*setting.Key, prefix)
	value := *setting.Value

	resolvedValue, err := cs.resolveValueIfNeeded(ctx, key, value)
	if err != nil {
		return err
	}

	results[key] = resolvedValue
	return nil
}

// resolveValueIfNeeded resolves the value if it's a Key Vault reference, otherwise returns the original value
func (cs *ConfigService) resolveValueIfNeeded(ctx context.Context, key, value string) (string, error) {
	if !cs.keyVaultService.IsKeyVaultReference(value) {
		return value, nil
	}

	resolvedValue, err := cs.keyVaultService.ResolveSecret(ctx, value)
	if err != nil {
		return "", fmt.Errorf("failed to resolve Key Vault reference for key '%s': %w", key, err)
	}

	return resolvedValue, nil
}
