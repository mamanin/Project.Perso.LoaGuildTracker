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

resource serviceBus 'Microsoft.ServiceBus/namespaces@2024-01-01' existing = {
  name: serviceBusName
}

resource serviceBusQueues 'Microsoft.ServiceBus/namespaces/queues@2024-01-01' = [for queue in queues: {
  parent: serviceBus
  name: queue.name
}]
