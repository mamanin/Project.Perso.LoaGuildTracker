// =======================================================================
// Service Bus Role Assignment Module
// -----------------------------------------------------------------------
// Module: rbac.servicebus.module.bicep
// Description: Creates role assignments for Service Bus resources
// Purpose: Standardizes the way role assignments are created for Service Bus
//          to ensure consistent RBAC implementation across the application.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { RbacRoleType } from '../../types/rbac.role.type.bicep'

@description('The name of the Service Bus namespace')
param serviceBusName string

@description('The name of the Service Bus queue')
param queueName string

@description('The principal ID to assign the role to')
param principalId string

@description('The roles to assign to the principal')
param roles RbacRoleType[]

resource serviceBus 'Microsoft.ServiceBus/namespaces@2025-05-01-preview' existing = {
  name: serviceBusName
}

resource queue 'Microsoft.ServiceBus/namespaces/queues@2025-05-01-preview' existing = {
  parent: serviceBus
  name: queueName
}

resource roleAssignments 'Microsoft.Authorization/roleAssignments@2022-04-01' = [for role in roles: {
  scope: queue
  name: guid(queue.id, principalId, role.id)
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', role.id)
    principalId: principalId
    description: role.description
  }
}]
