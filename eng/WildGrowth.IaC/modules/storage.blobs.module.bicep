// =======================================================================
// Storage Blobs Module
// -----------------------------------------------------------------------
// Module: storage.blobs.module.bicep
// Description: Deploys Azure Storage Blob Containers for the WildGrowth application
// Purpose: Creates blob containers in an existing storage account for storing
//          unstructured data like files, images, documents, and backups.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

@description('The name of the existing storage account')
param storageAccountName string

@description('Array of blob container names to create')
param containerNames string[]

@description('Access type for blob containers (None, Blob, or Container)')
@allowed([
  'None'
  'Blob'
  'Container'
])
param defaultPublicAccess string = 'None'

resource storageAccount 'Microsoft.Storage/storageAccounts@2024-01-01' existing = {
  name: storageAccountName
}

resource blobService 'Microsoft.Storage/storageAccounts/blobServices@2024-01-01' = {
  name: 'default'
  parent: storageAccount
}

resource blobContainers 'Microsoft.Storage/storageAccounts/blobServices/containers@2024-01-01' = [for containerName in containerNames: {
  name: containerName
  parent: blobService
  properties: {
    publicAccess: defaultPublicAccess
    metadata: {}
  }
}]

@description('The endpoint URL for accessing the storage blobs')
output storageBlobsEndpoint string = storageAccount.properties.primaryEndpoints.blob
