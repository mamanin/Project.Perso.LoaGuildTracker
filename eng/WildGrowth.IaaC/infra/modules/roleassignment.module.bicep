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

@description('The principal ID to assign the role to')
param principalId string

@description('The type of principal being assigned the role')
param principalType string = 'ServicePrincipal'

@description('The built-in role definition ID to assign to the principal')
param roleDefinitionId string

@description('Optional description of the role assignment')
param desc string = ''

@description('Resource scope to which the role should be assigned. Defaults to the current resource group.')
param scope string = resourceGroup().id

@description('Optional suffix to make the role assignment name unique')
param nameSuffix string = ''

// Create a unique name for the role assignment using GUID function
var roleAssignmentName = empty(nameSuffix) 
  ? guid(scope, principalId, roleDefinitionId)
  : guid(scope, principalId, roleDefinitionId, nameSuffix)

// Create the role assignment resource
resource roleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: roleAssignmentName
  scope: resourceGroup()
  properties: {
    roleDefinitionId: roleDefinitionId
    principalId: principalId
    principalType: principalType
    description: !empty(desc) ? desc : null
  }
}

// Define outputs that can be used by other processes
@description('The ID of the role assignment')
output id string = roleAssignment.id

@description('The name of the role assignment')
output name string = roleAssignment.name
