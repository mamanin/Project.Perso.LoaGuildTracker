package azure

import (
	"context"
	"fmt"
	"strings"
	"time"

	"github.com/Azure/azure-sdk-for-go/sdk/data/azappconfig"
)

// ConfigService provides methods to interact with Azure App Configuration.
type ConfigService struct {
	client   *azappconfig.Client
	keyVault *KeyVaultService
}

// NewConfigService creates a new ConfigService instance with the provided credentials and endpoint.
func NewConfigService(cred IdentityCredentials, endpoint string) (*ConfigService, error) {
	client, err := azappconfig.NewClient(endpoint, cred, nil)
	if err != nil {
		return nil, fmt.Errorf("failed to create App Configuration client: %w", err)
	}

	keyVault := NewKeyVaultService(cred)

	return &ConfigService{
		client:   client,
		keyVault: keyVault,
	}, nil
}

// GetConfigByPrefix retrieves all configuration settings with keys starting with the specified prefix.
func (cs *ConfigService) GetConfigByPrefix(prefix string) (map[string]string, error) {
	timeoutCtx, cancel := context.WithTimeout(context.Background(), 10*time.Second)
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

		if err := cs.processSettingsPage(page.Settings, prefix, results); err != nil {
			return nil, err
		}
	}

	return results, nil
}

// processSettingsPage processes a page of settings and adds them to the results map.
func (cs *ConfigService) processSettingsPage(s []azappconfig.Setting, prefix string, results map[string]string) error {
	for _, setting := range s {
		if err := cs.processSetting(setting, prefix, results); err != nil {
			return err
		}
	}
	return nil
}

// processSetting processes a single setting and adds it to the results map.
func (cs *ConfigService) processSetting(s azappconfig.Setting, prefix string, results map[string]string) error {
	key := strings.TrimPrefix(*s.Key, prefix)
	value := *s.Value

	value, err := cs.resolveValueIfNeeded(key, value)
	if err != nil {
		return err
	}

	results[key] = value
	return nil
}

// resolveValueIfNeeded resolves the value if it's a Key Vault reference, otherwise returns the original value.
func (cs *ConfigService) resolveValueIfNeeded(key, value string) (string, error) {
	s, ok := cs.keyVault.TryGetSecretRef(value)
	if !ok {
		return value, nil
	}

	value, err := cs.keyVault.ResolveSecret(s)
	if err != nil {
		return "", fmt.Errorf("failed to resolve Key Vault reference for key '%s': %w", key, err)
	}

	return value, nil
}
