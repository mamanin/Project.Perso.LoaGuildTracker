// =======================================================================
// Cosmos DB Database Module
// -----------------------------------------------------------------------
// Module: cosmos.database.module.bicep
// Description: Creates a database in an existing Azure Cosmos DB account
// Purpose: Organizes data for the WildGrowth application into a dedicated
//          logical container with specific throughput settings.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

@description('The name of the existing Cosmos DB account')
param cosmosDbAccountName string

@description('The name of the database to create')
param databaseName string

@description('The max throughput for the database (RU/s)')
@minValue(400)
param maxThroughput int = 400

resource cosmosDbAccount 'Microsoft.DocumentDB/databaseAccounts@2025-05-01-preview' existing = {
  name: cosmosDbAccountName
}

resource database 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2025-05-01-preview' = {
  parent: cosmosDbAccount
  name: databaseName
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    resource: {
      id: databaseName
    }
    options: {
      autoscaleSettings: {
        maxThroughput: maxThroughput
      }
    }
  }
}

@description('The Resource ID of the Cosmos DB database')
output id string = database.id

@description('The name of the Cosmos DB database')
output name string = database.name
