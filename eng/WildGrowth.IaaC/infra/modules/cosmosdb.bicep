// filepath: c:\Projects\Perso\LostArkGuild\eng\WildGrowth.IaaC\infra\modules\cosmosdb.bicep
// =======================================================================
// cosmosdb.bicep
// -----------------------------------------------------------------------
// Deploys an Azure Cosmos DB account for the WildGrowth application
// This resource provides a globally distributed, multi-model database
// service for storing guild data, player information, and activity logs.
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

@description('The location of the Cosmos DB account')
param location string = resourceGroup().location

@description('Resource tags')
param tags object = {}

@description('The default consistency level of the Cosmos DB account')
param defaultConsistencyLevel string = 'Session'

@description('The name of the database')
param databaseName string = 'WildGrowth'

@description('Array of container objects with name and partition key path')
param containers array = [
  {
    name: 'Items'
    partitionKeyPath: '/partitionKey'
    autoscale: true
    throughput: 400
  }
]

var consistencyPolicy = {
  Session: {
    defaultConsistencyLevel: 'Session'
    maxIntervalInSeconds: 5
    maxStalenessPrefix: 100
  }
  BoundedStaleness: {
    defaultConsistencyLevel: 'BoundedStaleness'
    maxStalenessPrefix: 100000
    maxIntervalInSeconds: 300
  }
  Strong: {
    defaultConsistencyLevel: 'Strong'
  }
  ConsistentPrefix: {
    defaultConsistencyLevel: 'ConsistentPrefix'
  }
  Eventual: {
    defaultConsistencyLevel: 'Eventual'
  }
}

// Define variable for resource name with trigram
var cosmosDbAccountName = '${prefix}cdb${number}'

resource cosmosDbAccount 'Microsoft.DocumentDB/databaseAccounts@2023-04-15' = {
  name: cosmosDbAccountName
  location: location
  tags: tags
  kind: 'GlobalDocumentDB'
  properties: {
    consistencyPolicy: consistencyPolicy[defaultConsistencyLevel]
    enableAutomaticFailover: true
    databaseAccountOfferType: 'Standard'
    enableFreeTier: false
    capabilities: [
      {
        name: 'EnableServerless'
      }
    ]
    locations: [
      {
        locationName: location
        failoverPriority: 0
        isZoneRedundant: false
      }
    ]
  }
}

resource cosmosDatabase 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2023-04-15' = {
  parent: cosmosDbAccount
  name: databaseName
  properties: {
    resource: {
      id: databaseName
    }
  }
}

@batchSize(1)
resource cosmosContainers 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2023-04-15' = [for container in containers: {
  parent: cosmosDatabase
  name: container.name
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
        automatic: true
        indexingMode: 'consistent'
      }
    }
    options: container.autoscale ? {
      autoscaleSettings: {
        maxThroughput: container.throughput * 10
      }
    } : {
      throughput: container.throughput
    }
  }
}]

@description('The URI of the Cosmos DB account')
output documentEndpoint string = cosmosDbAccount.properties.documentEndpoint

@description('The name of the Cosmos DB account')
output name string = cosmosDbAccount.name
