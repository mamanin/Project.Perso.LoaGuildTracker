// =======================================================================
// Key Vault Module
// -----------------------------------------------------------------------
// Module: keyvault.module.bicep
// Description: Deploys an Azure Key Vault for the WildGrowth application
// Purpose: This resource provides secure storage for application secrets, keys, and
//          certificates used by the application services and components.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { BuildResourceName } from '../functions/core.functions.bicep'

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
@allowed([
  'standard'
  'premium'
])
param skuName string = 'standard'

resource keyVault 'Microsoft.KeyVault/vaults@2024-11-01' = {
  name: BuildResourceName(prefix, 'kvt', number)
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
    softDeleteRetentionInDays: 30
    enableSoftDelete: true
    enablePurgeProtection: true
  }
}

@description('The resource ID of the Key Vault')
output id string = keyVault.id

@description('The name of the Key Vault')
output name string = keyVault.name

@description('The uri of the Key Vault')
output uri string = keyVault.properties.vaultUri
