package azure

import (
	"context"
	"encoding/json"
	"fmt"
	"net/url"
	"strings"
	"time"

	"github.com/Azure/azure-sdk-for-go/sdk/azidentity"
	"github.com/Azure/azure-sdk-for-go/sdk/security/keyvault/azsecrets"
)

// KeyVaultReference represents a Key Vault reference from Azure App Configuration
type KeyVaultReference struct {
	URI string `json:"uri"`
}

// KeyVaultService provides methods to interact with Azure Key Vault
type KeyVaultService struct {
	credentials *azidentity.DefaultAzureCredential
	clients     map[string]*azsecrets.Client // Cache clients by vault URL
}

// NewKeyVaultService creates a new instance of KeyVaultService
func NewKeyVaultService(credentials *azidentity.DefaultAzureCredential) *KeyVaultService {
	return &KeyVaultService{
		credentials: credentials,
		clients:     make(map[string]*azsecrets.Client),
	}
}

// IsKeyVaultReference checks if a configuration value is a Key Vault reference
func (kvs *KeyVaultService) IsKeyVaultReference(value string) bool {
	value = strings.TrimSpace(value)
	if !strings.HasPrefix(value, "{") || !strings.HasSuffix(value, "}") {
		return false
	}

	var kvRef KeyVaultReference
	err := json.Unmarshal([]byte(value), &kvRef)
	return err == nil && kvRef.URI != ""
}

// ResolveSecret resolves a Key Vault reference to the actual secret value
func (kvs *KeyVaultService) ResolveSecret(ctx context.Context, keyVaultRefValue string) (string, error) {
	timeoutCtx, cancel := context.WithTimeout(ctx, 10*time.Second)
	defer cancel()

	var kvRef KeyVaultReference
	err := json.Unmarshal([]byte(keyVaultRefValue), &kvRef)
	if err != nil {
		return "", fmt.Errorf("failed to parse Key Vault reference: %w", err)
	}

	vaultURL, secretName, secretVersion, err := parseKeyVaultURI(kvRef.URI)
	if err != nil {
		return "", fmt.Errorf("failed to parse Key Vault URI: %w", err)
	}

	client, err := kvs.getOrCreateClient(vaultURL)
	if err != nil {
		return "", fmt.Errorf("failed to create Key Vault client: %w", err)
	}

	var resp azsecrets.GetSecretResponse
	if secretVersion != "" {
		resp, err = client.GetSecret(timeoutCtx, secretName, secretVersion, nil)
	} else {
		resp, err = client.GetSecret(timeoutCtx, secretName, "", nil)
	}

	if err != nil {
		return "", fmt.Errorf("failed to retrieve secret '%s' from Key Vault '%s': %w", secretName, vaultURL, err)
	}

	if resp.Value == nil {
		return "", fmt.Errorf("secret '%s' has no value in Key Vault '%s'", secretName, vaultURL)
	}

	return *resp.Value, nil
}

// getOrCreateClient gets an existing client or creates a new one for the given vault URL
func (kvs *KeyVaultService) getOrCreateClient(vaultURL string) (*azsecrets.Client, error) {
	if client, exists := kvs.clients[vaultURL]; exists {
		return client, nil
	}

	client, err := azsecrets.NewClient(vaultURL, kvs.credentials, nil)
	if err != nil {
		return nil, err
	}

	kvs.clients[vaultURL] = client
	return client, nil
}

// parseKeyVaultURI parses a Key Vault secret URI and extracts the vault URL, secret name, and version
// URI format: https://{vault-name}.vault.azure.net/secrets/{secret-name}[/{secret-version}]
func parseKeyVaultURI(uri string) (vaultURL, secretName, secretVersion string, err error) {
	parsedURL, err := url.Parse(uri)
	if err != nil {
		return "", "", "", fmt.Errorf("invalid URI format: %w", err)
	}

	vaultURL = fmt.Sprintf("%s://%s", parsedURL.Scheme, parsedURL.Host)

	pathSegments := strings.Split(strings.Trim(parsedURL.Path, "/"), "/")
	if len(pathSegments) < 2 || pathSegments[0] != "secrets" {
		return "", "", "", fmt.Errorf("invalid Key Vault secret URI path: %s", parsedURL.Path)
	}

	secretName = pathSegments[1]

	if len(pathSegments) >= 3 && pathSegments[2] != "" {
		secretVersion = pathSegments[2]
	}

	return vaultURL, secretName, secretVersion, nil
}
