// filepath: c:\Projects\Perso\LostArkGuild\eng\WildGrowth.IaaC\infra\modules\webpubsub.bicep
// =======================================================================
// webpubsub.module.bicep
// -----------------------------------------------------------------------
// Deploys an Azure Web PubSub service for the WildGrowth application
// This resource enables real-time web communication between server and clients,
// supporting guild chat, event notifications, and activity updates.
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

@description('The location of the Web PubSub service')
param location string = resourceGroup().location

@description('Resource tags')
param tags object = {}

@description('The SKU of the Web PubSub service')
param sku object = {
  name: 'Standard_S1'
  capacity: 1
}

@description('Array of hub names to create')
param hubNames array = ['chat', 'notifications']

// Define variable for resource name with trigram
var webPubSubName = '${prefix}wps${number}'

resource webPubSub 'Microsoft.SignalRService/webPubSub@2023-03-01-preview' = {
  name: webPubSubName
  location: location
  tags: tags
  sku: {
    name: sku.name
    capacity: sku.capacity
  }
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    publicNetworkAccess: 'Enabled'
    tls: {
      clientCertEnabled: false
    }
  }
}

@batchSize(1)
resource webPubSubHubs 'Microsoft.SignalRService/webPubSub/hubs@2023-03-01-preview' = [for hubName in hubNames: {
  parent: webPubSub
  name: hubName
  properties: {
    eventHandlers: [
      {
        urlTemplate: 'https://${webPubSubName}.webpubsub.azure.com/api/hubs/${hubName}'
        userEventPattern: '*'
        systemEvents: [
          'connected'
          'disconnected'
        ]
      }
    ]
    anonymousConnectPolicy: 'allow'
  }
}]

@description('The host name of the Web PubSub service')
output hostName string = webPubSub.properties.hostName

@description('The endpoint of the Web PubSub service')
output endpoint string = webPubSub.properties.externalIP

@description('The resource ID of the Web PubSub service')
output resourceId string = webPubSub.id

@description('The name of the Web PubSub service')
output name string = webPubSub.name
