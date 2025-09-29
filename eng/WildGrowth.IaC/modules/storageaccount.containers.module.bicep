// =======================================================================
// Storage Containers Module
// -----------------------------------------------------------------------
// Module: storage.containers.module.bicep
// Description: Deploys Azure Storage Blob Containers for the WildGrowth application
// Purpose: Creates blob containers in an existing storage account for storing
//          unstructured data like files, images, documents, and backups.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { StorageAccountContainerType } from '../types/storageaccount.container.type.bicep'

@description('The name of the existing storage account')
param storageAccountName string

@description('Array of blob to create')
param containers StorageAccountContainerType[]

resource storageAccount 'Microsoft.Storage/storageAccounts@2024-01-01' existing = {
  name: storageAccountName
}

resource blobService 'Microsoft.Storage/storageAccounts/blobServices@2024-01-01' = {
  parent: storageAccount
  name: 'default'
}

resource blobContainers 'Microsoft.Storage/storageAccounts/blobServices/containers@2024-01-01' = [for container in containers: {
  parent: blobService
  name: container.name
  properties: {
    publicAccess: container.publicAccess
  }
}]

@description('The endpoint URL for accessing the storage blobs')
output storageBlobsEndpoint string = storageAccount.properties.primaryEndpoints.blob
