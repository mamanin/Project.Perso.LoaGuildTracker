// filepath: c:\Projects\Perso\LostArkGuild\eng\WildGrowth.IaaC\infra\modules\keyvault.bicep
// =======================================================================
// keyvault.module.bicep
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

// Define variable for resource name with trigram
var keyVaultName = '${prefix}kvt${number}'

resource keyVault 'Microsoft.KeyVault/vaults@2024-11-01' = {
  name: keyVaultName
  location: location
  tags: tags
  properties: {
    tenantId: subscription().tenantId
    sku: {
      family: 'A'
      name: skuName
    }
    enableRbacAuthorization: true
    accessPolicies: []
  }
}

@description('The name of the Key Vault')
output name string = keyVault.name

@description('The URI of the Key Vault')
output vaultUri string = keyVault.properties.vaultUri

@description('The resource ID of the Key Vault')
output id string = keyVault.id
