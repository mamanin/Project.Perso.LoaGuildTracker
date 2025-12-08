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

import { BuildResourceName } from '../functions/core.functions.bicep'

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

resource cosmosDbAccount 'Microsoft.DocumentDB/databaseAccounts@2025-05-01-preview' = {
  name: BuildResourceName(prefix, 'cdb', number)
  location: location
  kind: 'GlobalDocumentDB'
  identity: {
    type: 'SystemAssigned'
  }
  tags: tags
  properties: {
    databaseAccountOfferType: 'Standard'
    locations: [
      {
        locationName: location
        failoverPriority: 0
        isZoneRedundant: false
      }
    ]
  }
}

@description('The Resource ID of the Cosmos DB account')
output id string = cosmosDbAccount.id

@description('The name of the Cosmos DB account')
output name string = cosmosDbAccount.name

@description('The endpoint of the Cosmos DB account')
output endpoint string = cosmosDbAccount.properties.documentEndpoint
