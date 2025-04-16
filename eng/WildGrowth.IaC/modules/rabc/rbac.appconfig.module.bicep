// =======================================================================
// App Configuration Role Assignment Module
// -----------------------------------------------------------------------
// Module: rbac.appconfig.module.bicep
// Description: Creates role assignments for App Configuration resources
// Purpose: Standardizes the way role assignments are created for App Configuration
//          to ensure consistent RBAC implementation across the application.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { RbacRoleType } from '../../types/rbac.role.type.bicep'
import { rabcRoles } from '../../constants/rbac.role.constants.bicep'

@description('The name of the App Configuration instance')
param name string

@description('The principal ID to assign the role to')
param principalId string

@description('The roles to assign to the principal')
param roles RbacRoleType[]

@description('The list of role definitions to assignable to the principal')
var availableRoleIds = map(items(rabcRoles.appconfig), item => item.value.id)

resource appConfig 'Microsoft.AppConfiguration/configurationStores@2024-05-01' existing = {
  name: name
}

resource roleAssignments 'Microsoft.Authorization/roleAssignments@2022-04-01' = [for role in roles: if(contains(availableRoleIds, role.id)) {
  name: guid(appConfig.id, principalId, role.id)
  scope: appConfig
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', role.id)
    principalId: principalId
    description: role.description
  }
}]
