// =======================================================================
// Key Vault Keys Module
// -----------------------------------------------------------------------
// Module: keyvault.keys.module.bicep
// Description: Creates keys in an existing Azure Key Vault
// Purpose: Provisions encryption keys for the WildGrowth application
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { KeyVaultKeyType } from '../types/keyvault.key.type.bicep'

@description('The name of the Key Vault to add keys to')
param keyVaultName string

@description('Array of key configurations to create in the Key Vault')
param keys KeyVaultKeyType[] = []

@description('Resource tags')
param tags object = {}

resource keyVault 'Microsoft.KeyVault/vaults@2024-12-01-preview' existing = {
  name: keyVaultName
}

resource keyVaultKey 'Microsoft.KeyVault/vaults/keys@2024-12-01-preview' = [for key in keys: {
  parent: keyVault
  name: key.name
  tags: tags
  properties: {
    kty: key.type
    keySize: key.size
    keyOps: key.ops
    attributes: {
      enabled: true
      exportable: false
    }
  }
}]
