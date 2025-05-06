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
param accountName string

@description('The name of the Cosmos DB SQL database (optional). If not provided, assignments are applied at the account level.')
param databaseName string = ''

@description('The name of the Cosmos DB SQL database (optional). If not provided, assignments are applied at the account level.')
param containerName string = ''

@description('The principal ID to assign the role to')
param principalId string

@description('The roles to assign to the principal')
param roles RbacRoleType[]

resource cosmosDbAccount 'Microsoft.DocumentDB/databaseAccounts@2024-11-15' existing = {
  name: accountName
}

resource database 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2024-11-15' existing = if (!empty(databaseName)) {
  name: databaseName
  parent: cosmosDbAccount
}

resource container 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2024-11-15' existing = if (!empty(containerName)) {
  name: containerName
  parent: database
}

@description('The scope of the role assignment. If a container name is provided, the scope is at container level. If a database name is provided, the scope is at database level. Otherwise, the scope is at account level.')
var scope = !empty(containerName)
  ? '${cosmosDbAccount.id}/dbs/${database.name}/colls/${container.name}'
  : (!empty(databaseName)
    ? '${cosmosDbAccount.id}/dbs/${database.name}' 
    : cosmosDbAccount.id)

resource roleAssignmentsDatabase 'Microsoft.DocumentDB/databaseAccounts/sqlRoleAssignments@2024-11-15' = [for role in roles: {
  name: guid(scope, principalId, role.id)
  parent: cosmosDbAccount
  properties: {
    roleDefinitionId: resourceId('Microsoft.DocumentDB/databaseAccounts/sqlRoleDefinitions', accountName, role.id)
    principalId: principalId
    scope: scope
  }
}]
