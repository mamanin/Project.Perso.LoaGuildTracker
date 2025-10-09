package azure

import (
	"context"
	"encoding/json"
	"fmt"
	"net/url"
	"strings"
	"time"

	"github.com/Azure/azure-sdk-for-go/sdk/security/keyvault/azsecrets"
)

// SecretRef represents a Key Vault reference from Azure App Configuration.
type SecretRef struct {
	Uri string `json:"Uri"`
}

// KeyVaultService provides methods to interact with Azure Key Vault.
type KeyVaultService struct {
	cred    IdentityCredentials
	clients map[string]*azsecrets.Client // Cache clients by vault URL.
}

// NewKeyVaultService creates a new instance of KeyVaultService.
func NewKeyVaultService(cred IdentityCredentials) *KeyVaultService {
	return &KeyVaultService{
		cred:    cred,
		clients: make(map[string]*azsecrets.Client),
	}
}

// TryGetSecretRef checks if a configuration value is a Key Vault reference.
func (kvs *KeyVaultService) TryGetSecretRef(value string) (SecretRef, bool) {
	value = strings.TrimSpace(value)
	if !strings.HasPrefix(value, "{") || !strings.HasSuffix(value, "}") {
		return SecretRef{}, false
	}

	var s SecretRef
	err := json.Unmarshal([]byte(value), &s)
	if err != nil {
		return SecretRef{}, false
	}

	return s, true
}

// ResolveSecret resolves a Key Vault reference to the actual secret value.
func (kvs *KeyVaultService) ResolveSecret(s SecretRef) (string, error) {
	ctx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer cancel()

	vaultURL, n, err := parseKeyVaultURI(s.Uri)
	if err != nil {
		return "", fmt.Errorf("failed to parse Key Vault URI: %w", err)
	}

	client, err := kvs.getOrCreateClient(vaultURL)
	if err != nil {
		return "", fmt.Errorf("failed to create Key Vault client: %w", err)
	}

	resp, err := client.GetSecret(ctx, n, "", nil)
	if err != nil {
		return "", fmt.Errorf("failed to retrieve secret '%s' from Key Vault '%s': %w", n, vaultURL, err)
	}
	if resp.Value == nil {
		return "", fmt.Errorf("secret '%s' has no value in Key Vault '%s'", n, vaultURL)
	}

	return *resp.Value, nil
}

// getOrCreateClient gets an existing client or creates a new one for the given vault URL.
func (kvs *KeyVaultService) getOrCreateClient(vaultURL string) (*azsecrets.Client, error) {
	if client, exists := kvs.clients[vaultURL]; exists {
		return client, nil
	}

	client, err := azsecrets.NewClient(vaultURL, kvs.cred, nil)
	if err != nil {
		return nil, err
	}

	kvs.clients[vaultURL] = client
	return client, nil
}

// parseKeyVaultURI parses a Key Vault secret URI and extracts the vault URL, secret name, and version.
// URI format: `https://{vault-name}.vault.azure.net/secrets/{secret-name}`.
func parseKeyVaultURI(uri string) (vaultURL string, name string, err error) {
	parsedURL, err := url.Parse(uri)
	if err != nil {
		return "", "", fmt.Errorf("invalid URI format: %w", err)
	}

	vaultURL = fmt.Sprintf("%s://%s", parsedURL.Scheme, parsedURL.Host)

	pathSegments := strings.Split(strings.Trim(parsedURL.Path, "/"), "/")
	if len(pathSegments) < 2 || pathSegments[0] != "secrets" {
		return "", "", fmt.Errorf("invalid Key Vault secret URI path: %s", parsedURL.Path)
	}

	return vaultURL, pathSegments[1], nil
}
