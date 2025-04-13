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

// Define variable for resource name with trigram
var webPubSubName = '${prefix}wps${number}'

resource webPubSub 'Microsoft.SignalRService/webPubSub@2024-03-01' = {
  name: webPubSubName
  location: location
  tags: tags
  kind: 'WebPubSub'
  sku: {
    name: sku.name
    capacity: sku.capacity
  }
  identity: {
    type: 'SystemAssigned'
  }
}

@description('The host name of the Web PubSub service')
output hostName string = webPubSub.properties.hostName

@description('The endpoint of the Web PubSub service')
output endpoint string = webPubSub.properties.externalIP

@description('The resource ID of the Web PubSub service')
output resourceId string = webPubSub.id

@description('The name of the Web PubSub service')
output name string = webPubSub.name
