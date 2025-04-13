// =======================================================================
// Cosmos DB Containers Module
// -----------------------------------------------------------------------
// Module: cosmos.containers.module.bicep
// Description: Creates containers in an existing Azure Cosmos DB database
// Purpose: Provides specific containers for storing different types of data
//          in the WildGrowth application with defined schemas and indexing policies.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

@description('The name of the existing Cosmos DB account')
param cosmosDbAccountName string

@description('The name of the existing database')
param databaseName string

@description('Array of container configurations to create')
param containers array = [
  {
    name: 'players'
    partitionKey: '/id'
    throughput: 400
    indexingPolicy: {}
  }
]

resource cosmosDbAccount 'Microsoft.DocumentDB/databaseAccounts@2024-11-15' existing = {
  name: cosmosDbAccountName
}

resource database 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2024-11-15' existing = {
  name: databaseName
  parent: cosmosDbAccount
}

resource container 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2024-11-15' = [for container in containers: {
  name: container.name
  parent: database
  properties: {
    resource: {
      id: container.name
      partitionKey: {
        paths: [
          container.partitionKey
        ]
        kind: 'Hash'
      }
      indexingPolicy: container.indexingPolicy
    }
    options: {
      throughput: container.throughput
      autoscaleSettings: {
        maxThroughput: (container.throughput) * 10
      }
    }
  }
}]
