// =======================================================================
// Web PubSub Module
// -----------------------------------------------------------------------
// Module: webpubsub.module.bicep
// Description: Deploys an Azure Web PubSub service for the WildGrowth application
// Purpose: Enables real-time web communication between server and clients,
//          supporting guild chat, event notifications, and activity updates.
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

@description('The location of the Web PubSub service')
param location string = resourceGroup().location

@description('Resource tags')
param tags object = {}

@description('The SKU of the Web PubSub service')
@allowed([
  'Free_F1'
  'Standard_S1'
])
param sku string = 'Standard_S1'

resource webPubSub 'Microsoft.SignalRService/webPubSub@2025-01-01-preview' = {
  name: BuildResourceName(prefix, 'wps', number)
  location: location
  sku: {
    name: sku
    capacity: 1
  }
  kind: 'WebPubSub'
  identity: {
    type: 'SystemAssigned'
  }
  tags: tags
}

@description('The resource ID of the Web PubSub service')
output id string = webPubSub.id

@description('The name of the Web PubSub service')
output name string = webPubSub.name

@description('The host name of the Web PubSub service')
output hostName string = webPubSub.properties.hostName
