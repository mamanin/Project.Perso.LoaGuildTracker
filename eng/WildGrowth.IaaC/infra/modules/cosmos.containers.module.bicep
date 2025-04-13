// =======================================================================
// Cosmos DB Containers Module
// -----------------------------------------------------------------------
// Module: cosmos.containers.module.bicep
// Description: Deploys multiple containers within a Cosmos DB SQL Database
// Purpose: Creates containers/collections for storing specific 
//          data entities in the WildGrowth application.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

@description('The name of the Cosmos DB account')
param cosmosDbAccountName string

@description('The name of the database')
param databaseName string

@description('Array of container configurations to create')
param containers array = [
  {
    name: 'default'
    partitionKeyPath: '/id'
    throughput: 1000
  }
]

@description('Resource tags')
param tags object = {}

resource cosmosDbAccount 'Microsoft.DocumentDB/databaseAccounts@2024-11-15' existing = {
  name: cosmosDbAccountName
}

resource cosmosDatabase 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2024-11-15' existing = {
  parent: cosmosDbAccount
  name: databaseName
}

resource container 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2024-11-15' = [for container in containers: {
  parent: cosmosDatabase
  name: container.name
  tags: tags
  properties: {
    resource: {
      id: container.name
      partitionKey: {
        paths: [
          container.partitionKeyPath
        ]
        kind: 'Hash'
      }
      indexingPolicy: {
        indexingMode: 'consistent'
        automatic: true
        includedPaths: []
      }
    }
    options: {
      throughput: container.throughput ?? 1000
      autoscaleSettings: {
        maxThroughput: (container.throughput ?? 1000) * 10
      }
    }
  }
}]
