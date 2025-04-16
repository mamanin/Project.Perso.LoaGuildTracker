// =======================================================================
// Web PubSub Role Assignment Module
// -----------------------------------------------------------------------
// Module: rbac.webpubsub.module.bicep
// Description: Creates role assignments for Web PubSub resources
// Purpose: Standardizes the way role assignments are created for Web PubSub
//          to ensure consistent RBAC implementation across the application.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { RbacRoleType } from '../../types/rbac.role.type.bicep'
import { rabcRoles } from '../../constants/rbac.role.constants.bicep'

@description('The name of the Web PubSub service')
param name string

@description('The principal ID to assign the role to')
param principalId string

@description('The roles to assign to the principal')
param roles RbacRoleType[]

@description('The list of role definitions to assignable to the principal')
var availableRoleIds = map(items(rabcRoles.webpubsub), item => item.value.id)

resource webPubSub 'Microsoft.SignalRService/webPubSub@2024-03-01' existing = {
  name: name
}

resource roleAssignments 'Microsoft.Authorization/roleAssignments@2022-04-01' = [for role in roles: if(contains(availableRoleIds, role.id)) {
  name: guid(webPubSub.id, principalId, role.id)
  scope: webPubSub
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', role.id)
    principalId: principalId
    description: role.description
  }
}]
