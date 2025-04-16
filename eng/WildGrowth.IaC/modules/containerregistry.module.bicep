// =======================================================================
// Container Registry Module
// -----------------------------------------------------------------------
// Module: containerregistry.module.bicep
// Description: Deploys an Azure Container Registry (ACR) for storing container images
// Purpose: Used by the WildGrowth application to store and manage Docker images
//          for deployment to container-based services.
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

@description('The Azure region for the Container Registry')
param location string = resourceGroup().location

@description('Tags to apply to the Container Registry')
param tags object = {}

@description('SKU for Container Registry')
@allowed([
  'Basic'
  'Standard'
  'Premium'
])
param sku string = 'Basic'

resource containerRegistry 'Microsoft.ContainerRegistry/registries@2023-07-01' = {
  name: BuildResourceName(prefix, 'acr', number)
  location: location
  tags: tags
  sku: {
    name: sku
  }
}

@description('The resource ID of the Container Registry')
output id string = containerRegistry.id

@description('The name of the Container Registry')
output name string = containerRegistry.name

@description('The login server for the Container Registry')
output loginServer string = containerRegistry.properties.loginServer
