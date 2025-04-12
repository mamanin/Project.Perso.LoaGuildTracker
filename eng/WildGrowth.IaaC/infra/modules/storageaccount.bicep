// filepath: c:\Projects\Perso\LostArkGuild\eng\WildGrowth.IaaC\infra\modules\storageaccount.bicep
// =======================================================================
// storageaccount.bicep
// -----------------------------------------------------------------------
// Deploys an Azure Storage Account for the WildGrowth application
// This resource provides blob, file, queue, and table storage services for
// application data, backups, and static content hosting.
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

@description('The location of the storage account')
param location string = resourceGroup().location

@description('Resource tags')
param tags object = {}

@description('The SKU name for the storage account')
param skuName string = 'Standard_LRS'

@description('The kind of storage account')
param kind string = 'StorageV2'

@description('Enable hierarchical namespace for the storage account (required for Data Lake Storage)')
param enableHierarchicalNamespace bool = false

// Define variable for resource name with trigram - storage accounts can't have hyphens and must be lowercase
var storageAccountName = replace(toLower('${prefix}sta${number}'), '-', '')

resource storageAccount 'Microsoft.Storage/storageAccounts@2022-09-01' = {
  name: storageAccountName
  location: location
  tags: tags
  sku: {
    name: skuName
  }
  kind: kind
  properties: {
    accessTier: 'Hot'
    allowBlobPublicAccess: false
    allowSharedKeyAccess: true
    encryption: {
      services: {
        blob: {
          enabled: true
        }
        file: {
          enabled: true
        }
        queue: {
          enabled: true
        }
        table: {
          enabled: true
        }
      }
      keySource: 'Microsoft.Storage'
    }
    minimumTlsVersion: 'TLS1_2'
    networkAcls: {
      bypass: 'AzureServices'
      defaultAction: 'Allow'
    }
    supportsHttpsTrafficOnly: true
    isHnsEnabled: enableHierarchicalNamespace
  }
}

resource blobServices 'Microsoft.Storage/storageAccounts/blobServices@2022-09-01' = {
  parent: storageAccount
  name: 'default'
}

resource tableServices 'Microsoft.Storage/storageAccounts/tableServices@2022-09-01' = {
  parent: storageAccount
  name: 'default'
}

resource queueServices 'Microsoft.Storage/storageAccounts/queueServices@2022-09-01' = {
  parent: storageAccount
  name: 'default'
}

@description('The name of the storage account')
output name string = storageAccount.name

@description('The ID of the storage account')
output id string = storageAccount.id

@description('The blob endpoint URL of the storage account')
output blobEndpoint string = storageAccount.properties.primaryEndpoints.blob

@description('The table endpoint URL of the storage account')
output tableEndpoint string = storageAccount.properties.primaryEndpoints.table

@description('The queue endpoint URL of the storage account')
output queueEndpoint string = storageAccount.properties.primaryEndpoints.queue

@description('The connection string for the storage account')
output connectionString string = 'DefaultEndpointsProtocol=https;AccountName=${storageAccount.name};EndpointSuffix=${environment().suffixes.storage};AccountKey=${listKeys(storageAccount.id, storageAccount.apiVersion).keys[0].value}'
