// =======================================================================
// App Configuration Key Values Module
// -----------------------------------------------------------------------
// Module: appconfig.keyvalues.module.bicep
// Description: Deploys key-value pairs to an Azure App Configuration service
// Purpose: This module allows for declarative configuration of application settings
//          that will be consumed by the WildGrowth application services.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { KeyValueType } from '../types/keyvalue.type.bicep'

@description('The name of the App Configuration service')
param appConfigName string

@description('Resource tags')
param tags object = {}

@description('The name of the application to be used in the keys base')
param app string

@description('The key-value pairs to deploy to the App Configuration service')
@minLength(1)
param configurations KeyValueType[]

var sentinel = {
  name: 'Settings:Sentinel'
  value: guid(uniqueString(resourceGroup().id, deployment().name))
}

resource appConfig 'Microsoft.AppConfiguration/configurationStores@2024-05-01' existing = {
  name: appConfigName
}

@batchSize(50)
resource configEntries 'Microsoft.AppConfiguration/configurationStores/keyValues@2024-05-01' = [for item in concat(configurations, [sentinel]): {
  parent: appConfig
  name: item.name
  properties: {
    value: '${app}:${item.value}'
    contentType: 'text/plain'
    tags: tags
  }
}]
