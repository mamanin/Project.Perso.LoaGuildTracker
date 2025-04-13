// filepath: c:\Projects\Perso\LostArkGuild\eng\WildGrowth.IaaC\infra\modules\storageaccount.bicep
// =======================================================================
// storage.module.bicep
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

// Define variable for resource name with trigram
var storageAccountName = '${prefix}sto${number}'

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
    allowSharedKeyAccess: false
    supportsHttpsTrafficOnly: true
    minimumTlsVersion: 'TLS1_2'
  }
}

@description('The name of the storage account')
output name string = storageAccount.name

@description('The ID of the storage account')
output id string = storageAccount.id
