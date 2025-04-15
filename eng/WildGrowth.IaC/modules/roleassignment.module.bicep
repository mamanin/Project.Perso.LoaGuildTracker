// =======================================================================
// Role Assignment Module
// -----------------------------------------------------------------------
// Module: roleassignment.module.bicep
// Description: Creates role assignments between principals and Azure resources
// Purpose: Standardizes the way role assignments are created to ensure
//          consistent RBAC implementation across the application.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

@description('The scope ID of the resource assignment is being created for')
param scopeId string

@description('The principal ID to assign the role to')
param principalId string

@description('The built-in role definition ID to assign to the principal')
param roleDefinitionId string

@description('Optional description of the role assignment')
param desc string?

resource roleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(scopeId, principalId, roleDefinitionId)
  // TODO: add scope
  properties: {
    roleDefinitionId: roleDefinitionId
    principalId: principalId
    description: desc
  }
}

@description('The ID of the role assignment')
output id string = roleAssignment.id

@description('The name of the role assignment')
output name string = roleAssignment.name
