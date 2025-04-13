// =======================================================================
// Cosmos DB Module
// -----------------------------------------------------------------------
// Module: cosmos.module.bicep
// Description: Deploys an Azure Cosmos DB account for the WildGrowth application
// Purpose: This resource provides a globally distributed, multi-model database
//          service for storing guild data, player information, and activity logs.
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

// Define variable for resource name with trigram
var cosmosDbAccountName = '${prefix}cdb${number}'

resource cosmosDbAccount 'Microsoft.DocumentDB/databaseAccounts@2024-11-15' = {
  name: cosmosDbAccountName
  location: location
  tags: tags
  kind: 'GlobalDocumentDB'
  properties: {
    databaseAccountOfferType: 'Standard'
    enableFreeTier: true
    locations: [
      {
        locationName: location
        failoverPriority: 0
        isZoneRedundant: false
      }
    ]
  }
}

@description('The URI of the Cosmos DB account')
output documentEndpoint string = cosmosDbAccount.properties.documentEndpoint

@description('The name of the Cosmos DB account')
output name string = cosmosDbAccount.name

@description('The Resource ID of the Cosmos DB account')
output id string = cosmosDbAccount.id
