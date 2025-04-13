// =======================================================================
// Cosmos DB Database Module
// -----------------------------------------------------------------------
// Module: cosmos.database.module.bicep
// Description: Deploys a SQL Database within an Azure Cosmos DB account
// Purpose: Creates a database to organize containers for
//          the WildGrowth application data.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

@description('The name of the Cosmos DB account')
param cosmosDbAccountName string

@description('The name of the database')
param databaseName string

@description('Resource tags')
param tags object = {}

resource cosmosDbAccount 'Microsoft.DocumentDB/databaseAccounts@2024-11-15' existing = {
  name: cosmosDbAccountName
}

resource cosmosDatabase 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2024-11-15' = {
  parent: cosmosDbAccount
  name: databaseName
  tags: tags
  properties: {
    resource: {
      id: databaseName
    }
  }
}

@description('The Resource ID of the SQL Database')
output id string = cosmosDatabase.id

@description('The name of the SQL Database')
output name string = cosmosDatabase.name
