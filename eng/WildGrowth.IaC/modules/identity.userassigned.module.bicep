// filepath: c:\Projects\Perso\LostArkGuild\eng\WildGrowth.IaC\modules\identity.userassigned.module.bicep
// =======================================================================
// User Assigned Identity Module
// -----------------------------------------------------------------------
// Module: identity.userassigned.module.bicep
// Description: Deploys an Azure User Assigned Managed Identity for the WildGrowth application
// Purpose: This resource provides a managed identity that can be used by application
//          components to authenticate to Azure services without storing credentials.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { BuildResourceName } from '../functions/core.functions.bicep'

@description('The naming prefix for resource naming')
@minLength(4)
param prefix string

@description('The number for resource naming')
@minLength(3)
param number string = '001'

@description('The location of the User Assigned Identity')
param location string = resourceGroup().location

@description('Resource tags')
param tags object = {}

resource apiIdentity 'Microsoft.ManagedIdentity/userAssignedIdentities@2023-01-31' = {
  name: BuildResourceName(prefix, 'uai', number)
  location: location
  tags: tags
}

@description('The resource ID of the User Assigned Identity')
output id string = apiIdentity.id

@description('The principal ID of the User Assigned Identity')
output principalId string = apiIdentity.properties.principalId

@description('The client ID of the User Assigned Identity used for authentication to Azure services')
output clientId string = apiIdentity.properties.clientId
