// =======================================================================
// Service Bus Module
// -----------------------------------------------------------------------
// Module: servicebus.module.bicep
// Description: Deploys an Azure Service Bus namespace for the WildGrowth application
// Purpose: This resource provides a reliable messaging infrastructure for integrating
//          application components and services through asynchronous messaging.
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

@description('The location of the Service Bus namespace')
param location string = resourceGroup().location

@description('Resource tags')
param tags object = {}

@description('The SKU name for the Service Bus namespace')
@allowed([
  'Basic'
  'Standard'
  'Premium'
])
param sku string = 'Basic'

resource serviceBusNamespace 'Microsoft.ServiceBus/namespaces@2025-05-01-preview' = {
  name: BuildResourceName(prefix, 'sbn', number)
  location: location
  sku: {
    name: sku
    tier: sku
  }
  identity: {
    type: 'SystemAssigned'
  }
  tags: tags
}

@description('The resource ID of the Service Bus namespace')
output id string = serviceBusNamespace.id

@description('The name of the Service Bus namespace')
output name string = serviceBusNamespace.name
