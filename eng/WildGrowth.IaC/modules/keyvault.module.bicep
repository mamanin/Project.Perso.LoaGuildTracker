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
import { KeyVaultAccessPolicyType } from '../types/keyvault.accesspolicy.type.bicep'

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

@description('Access policies for the Key Vault')
param accessPolicies KeyVaultAccessPolicyType[] = []

resource keyVault 'Microsoft.KeyVault/vaults@2025-05-01' = {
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
    softDeleteRetentionInDays: 30
    enableSoftDelete: true
    enablePurgeProtection: true
    accessPolicies: [for policy in accessPolicies: {
      tenantId: subscription().tenantId
      objectId: policy.objectId
      permissions: {
        keys: policy.permissions.?keys ?? []
        secrets: policy.permissions.?secrets ?? []
        certificates: policy.permissions.?certificates ?? []
      }
    }]
  }
}

@description('The resource ID of the Key Vault')
output id string = keyVault.id

@description('The name of the Key Vault')
output name string = keyVault.name

@description('The uri of the Key Vault')
output uri string = keyVault.properties.vaultUri
