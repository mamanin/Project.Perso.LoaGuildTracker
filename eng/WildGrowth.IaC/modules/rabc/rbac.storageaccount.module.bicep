// =======================================================================
// Storage Role Assignment Module
// -----------------------------------------------------------------------
// Module: rbac.storage.module.bicep
// Description: Creates role assignments for Storage Account resources
// Purpose: Standardizes the way role assignments are created for Storage Accounts
//          to ensure consistent RBAC implementation across the application.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { RbacRoleType } from '../../types/rbac.role.type.bicep'
import { rabcRoles } from '../../constants/rbac.role.constants.bicep'

@description('The name of the Storage Account')
param name string

@description('The principal ID to assign the role to')
param principalId string

@description('The roles to assign to the principal')
param roles RbacRoleType[]

@description('The list of role definitions to assignable to the principal')
var availableRoleIds = map(items(rabcRoles.storageaccount), item => item.value.id)

resource storageAccount 'Microsoft.Storage/storageAccounts@2024-01-01' existing = {
  name: name
}

resource roleAssignments 'Microsoft.Authorization/roleAssignments@2022-04-01' = [for role in roles: if(contains(availableRoleIds, role.id)) {
  name: guid(storageAccount.id, principalId, role.id)
  scope: storageAccount
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', role.id)
    principalId: principalId
    description: role.description
  }
}]
