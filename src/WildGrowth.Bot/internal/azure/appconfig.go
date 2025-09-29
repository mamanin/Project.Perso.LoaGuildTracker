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
	client *azappconfig.Client
}

// NewConfigService creates a new instance of ConfigService
func NewConfigService(credentials *azidentity.DefaultAzureCredential, endpoint string) (*ConfigService, error) {
	client, err := azappconfig.NewClient(endpoint, credentials, nil)
	if err != nil {
		return nil, fmt.Errorf("failed to create App Configuration client: %w", err)
	}

	return &ConfigService{
		client: client,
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

		for _, setting := range page.Settings {
			if setting.Key == nil || setting.Value == nil {
				continue
			}

			results[strings.TrimPrefix(*setting.Key, prefix)] = *setting.Value
		}
	}

	return results, nil
}
