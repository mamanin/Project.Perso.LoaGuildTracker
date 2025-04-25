// =======================================================================
// Cosmos DB SQL Role Assignment Module
// -----------------------------------------------------------------------
// Module: sqlrbac.cosmos.module.bicep
// Description: Creates sql role assignments for Cosmos DB resources
// Purpose: Standardizes the way sql role assignments are created for Cosmos DB
//          to ensure consistent RBAC implementation across the application.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { RbacRoleType } from '../../types/rbac.role.type.bicep'
import { rabcRoles } from '../../constants/rbac.role.constants.bicep'

@description('The name of the Cosmos DB account')
param name string

@description('The principal ID to assign the role to')
param principalId string

@description('The roles to assign to the principal')
param roles RbacRoleType[]

resource cosmosDbAccount 'Microsoft.DocumentDB/databaseAccounts@2024-11-15' existing = {
  name: name
}

resource roleAssignments 'Microsoft.DocumentDB/databaseAccounts/sqlRoleAssignments@2024-11-15' = [for role in roles: {
  parent: cosmosDbAccount
  name: guid(cosmosDbAccount.id, principalId, role.id)
  properties: {
    roleDefinitionId: resourceId('Microsoft.DocumentDB/databaseAccounts/sqlRoleDefinitions', name, role.id)
    principalId: principalId
    scope: cosmosDbAccount.id
  }
}]
