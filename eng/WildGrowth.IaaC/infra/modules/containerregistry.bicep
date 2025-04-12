// =======================================================================
// containerregistry.bicep
// -----------------------------------------------------------------------
// Deploys an Azure Container Registry (ACR) for storing container images
// Used by the WildGrowth application to store and manage Docker images
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

@description('The Azure region for the Container Registry')
param location string

@description('Prefix to use for resource naming')
@minLength(4)
param prefix string

@description('Number suffix for resource')
@minLength(3)
param number string = '001'

@description('Tags to apply to the Container Registry')
param tags object = {}

@description('SKU for Container Registry')
param sku string = 'Basic'

@description('Enable admin user for Container Registry')
param adminUserEnabled bool = true

// Resource naming
var containerRegistryName = '${prefix}acr${number}'

// Deploy Container Registry
resource containerRegistry 'Microsoft.ContainerRegistry/registries@2023-07-01' = {
  name: containerRegistryName
  location: location
  tags: tags
  sku: {
    name: sku
  }
  properties: {
    adminUserEnabled: adminUserEnabled
  }
}

// Outputs
output id string = containerRegistry.id
output name string = containerRegistry.name
output loginServer string = containerRegistry.properties.loginServer
