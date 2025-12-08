// =======================================================================
// App Configuration Module
// -----------------------------------------------------------------------
// Module: appconfig.module.bicep
// Description: Deploys an Azure App Configuration service for the WildGrowth application
// Purpose: This resource provides a centralized place to manage application settings and
//          feature flags that can be dynamically configured across all application services.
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

@description('The location of the App Configuration service')
param location string = resourceGroup().location

@description('Resource tags')
param tags object = {}

@description('The SKU name for the App Configuration service')
@allowed([
  'Free'
  'Developer'
  'Standard'
])
param sku string = 'Standard'

resource appConfig 'Microsoft.AppConfiguration/configurationStores@2025-02-01-preview' = {
  name: BuildResourceName(prefix, 'cfg', number)
  location: location
  sku: {
    name: sku
  }
  identity: {
    type: 'SystemAssigned'
  }
  tags: tags
}

@description('The resource ID of the App Configuration service')
output id string = appConfig.id

@description('The name of the App Configuration service')
output name string = appConfig.name
