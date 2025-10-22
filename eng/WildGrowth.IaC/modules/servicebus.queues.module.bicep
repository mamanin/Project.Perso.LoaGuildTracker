// =======================================================================
// Service Bus Subscription Module
// -----------------------------------------------------------------------
// Module: servicebus.subscription.module.bicep
// Description: Deploys Service Bus Topics and Subscriptions for the WildGrowth application
// Purpose: This module creates topics, subscriptions, and SQL filter rules for the 
//          pub/sub messaging patterns in the application.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { ServiceBusQueueType } from '../types/servicebus.queue.type.bicep'

@description('The name of the Service Bus')
param serviceBusName string

@description('The queues to create')
@minLength(1)
param queues ServiceBusQueueType[]

resource serviceBus 'Microsoft.ServiceBus/namespaces@2025-05-01-preview' existing = {
  name: serviceBusName
}

resource serviceBusQueues 'Microsoft.ServiceBus/namespaces/queues@2025-05-01-preview' = [for queue in queues: {
  parent: serviceBus
  name: queue.name
  properties:{
    maxDeliveryCount: queue.?maxDeliveryCount ?? 3
  }
}]
