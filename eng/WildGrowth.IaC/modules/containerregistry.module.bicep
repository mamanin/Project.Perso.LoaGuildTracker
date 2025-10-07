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

@description('Resource tags')
param tags object = {}

@description('SKU for Container Registry')
@allowed([
  'Basic'
  'Standard'
  'Premium'
])
param sku string = 'Basic'

resource containerRegistry 'Microsoft.ContainerRegistry/registries@2025-05-01-preview' = {
  name: BuildResourceName(prefix, 'acr', number)
  location: location
  sku: {
    name: sku
  }
  tags: tags
}

@description('The resource ID of the Container Registry')
output id string = containerRegistry.id

@description('The name of the Container Registry')
output name string = containerRegistry.name

@description('The login server for the Container Registry')
output loginServer string = containerRegistry.properties.loginServer
