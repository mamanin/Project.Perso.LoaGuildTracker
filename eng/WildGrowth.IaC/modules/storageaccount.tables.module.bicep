// =======================================================================
// Storage Tables Module
// -----------------------------------------------------------------------
// Module: storage.tables.module.bicep
// Description: Deploys Azure Storage Tables for the WildGrowth application
// Purpose: Creates tables in an existing storage account for storing
//          structured NoSQL data like player statistics, events, and guild records.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

@description('The name of the existing storage account where tables will be created')
param storageAccountName string

@description('Array of table names to create in the storage account')
param tableNames string[]

resource storageAccount 'Microsoft.Storage/storageAccounts@2025-01-01' existing = {
  name: storageAccountName
}

resource tableService 'Microsoft.Storage/storageAccounts/tableServices@2025-01-01' = {
  parent: storageAccount
  name: 'default'
}

resource tables 'Microsoft.Storage/storageAccounts/tableServices/tables@2025-01-01' = [
  for tableName in tableNames: {
    parent: tableService
    name: tableName
  }
]

@description('The endpoint URL for accessing the storage tables')
output storageTablesEndpoint string = storageAccount.properties.primaryEndpoints.table
