package azure

import (
    "fmt"

    "github.com/Azure/azure-sdk-for-go/sdk/azidentity"
)

// IdentityCredentials provides Azure identity credentials
type IdentityCredentials struct {
    Default *azidentity.DefaultAzureCredential
}

// NewIdentityCredentials retrieves Azure identity credentials using DefaultAzureCredential
func NewIdentityCredentials() (*IdentityCredentials, error) {
    credentials, err := azidentity.NewDefaultAzureCredential(nil)
    if err != nil {
        return nil, fmt.Errorf("failed to create Azure credentials: %w", err)
    }

    return &IdentityCredentials{
        Default: credentials,
    }, nil
}
