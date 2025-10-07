// =======================================================================
// Key Vault Secrets Module
// -----------------------------------------------------------------------
// Module: keyvault.secrets.module.bicep
// Description: Manages secrets within an Azure Key Vault
// Purpose: This module deploys secrets to a Key Vault instance for
//          secure storage and management of application secrets.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { KeyValueType } from '../types/keyvalue.type.bicep'

@description('The name of the KeyVault')
param keyVaultName string

@description('The array of secret configurations to create')
@minLength(1)
param secrets KeyValueType[]

@description('Resource tags')
param tags object = {}

resource keyVault 'Microsoft.KeyVault/vaults@2024-12-01-preview' existing = {
  name: keyVaultName
}

@batchSize(1)
resource keyVaultSecret 'Microsoft.KeyVault/vaults/secrets@2024-12-01-preview' = [for secret in secrets: {
  parent: keyVault
  name: secret.name
  tags: tags
  properties: {
    value: secret.value
    contentType: 'text/plain'
  }
}]
