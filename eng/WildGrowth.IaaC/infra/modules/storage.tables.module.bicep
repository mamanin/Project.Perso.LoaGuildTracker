// =======================================================================
// storage.tables.module.bicep
// -----------------------------------------------------------------------
// Deploys Azure Storage Tables for the WildGrowth application
// This module creates tables in an existing storage account for storing
// structured NoSQL data like player statistics, events, and guild records.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

@description('The name of the existing storage account')
param storageAccountName string

@description('Array of table names to create')
param tableNames string[]

resource storageAccount 'Microsoft.Storage/storageAccounts@2024-01-01' existing = {
  name: storageAccountName
}

resource tableService 'Microsoft.Storage/storageAccounts/tableServices@2023-05-01' = {
  name: 'default'
  parent: storageAccount
}

resource table 'Microsoft.Storage/storageAccounts/tableServices/tables@2023-05-01' = [
  for tableName in tableNames: {
    name: tableName
    parent: tableService
  }
]

output storageTablesEndpoint string = storageAccount.properties.primaryEndpoints.table
