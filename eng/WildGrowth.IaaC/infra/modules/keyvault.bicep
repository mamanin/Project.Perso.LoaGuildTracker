// filepath: c:\Projects\Perso\LostArkGuild\eng\WildGrowth.IaaC\infra\modules\keyvault.bicep
// =======================================================================
// keyvault.bicep
// -----------------------------------------------------------------------
// Deploys an Azure Key Vault for the WildGrowth application
// This resource provides secure storage for application secrets, keys, and
// certificates used by the application services and components.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

@description('The naming prefix for resource naming')
@minLength(4)
param prefix string

@description('The number for resource naming')
@minLength(3)
param number string = '001'

@description('The location of the Key Vault')
param location string = resourceGroup().location

@description('Resource tags')
param tags object = {}

@description('The SKU name for the Key Vault')
param skuName string = 'standard'

@description('Whether Azure VMs are permitted to retrieve certificates stored as secrets from the Key Vault')
param enableVaultForDeployment bool = true

@description('Whether Azure Resource Manager is permitted to retrieve secrets from the Key Vault')
param enableVaultForTemplateDeployment bool = true

@description('Whether Azure Disk Encryption is permitted to retrieve secrets from the vault and unwrap keys')
param enableVaultForDiskEncryption bool = true

// Define variable for resource name with trigram
var keyVaultName = '${prefix}kev${number}'

resource keyVault 'Microsoft.KeyVault/vaults@2023-02-01' = {
  name: keyVaultName
  location: location
  tags: tags
  properties: {
    tenantId: subscription().tenantId
    sku: {
      family: 'A'
      name: skuName
    }
    enabledForDeployment: enableVaultForDeployment
    enabledForTemplateDeployment: enableVaultForTemplateDeployment
    enabledForDiskEncryption: enableVaultForDiskEncryption
    enableRbacAuthorization: true // Use RBAC for access control
    enableSoftDelete: true // Enable soft delete for recovery
    softDeleteRetentionInDays: 90
    publicNetworkAccess: 'Enabled'
    accessPolicies: []
  }
}

@description('The name of the Key Vault')
output name string = keyVault.name

@description('The URI of the Key Vault')
output vaultUri string = keyVault.properties.vaultUri

@description('The resource ID of the Key Vault')
output id string = keyVault.id
