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

import { AppConfigKeyValueType } from '../types/appconfig.keyvalue.type.bicep'

@description('The name of the App Configuration service')
param appConfigName string

@description('The prefix to apply to all keys')
param keysPrefix string

@description('Resource tags')
param tags object = {}

@description('The key-value pairs to deploy to the App Configuration service')
@minLength(1)
param configurations AppConfigKeyValueType[]

var sentinel = {
  name: 'Settings:Sentinel'
  value: guid(uniqueString(resourceGroup().id, deployment().name))
}

resource appConfig 'Microsoft.AppConfiguration/configurationStores@2025-02-01-preview' existing = {
  name: appConfigName
}

@batchSize(50)
resource configEntries 'Microsoft.AppConfiguration/configurationStores/keyValues@2024-05-01' = [for item in concat(configurations, [sentinel]): {
  parent: appConfig
  name: '${keysPrefix}:${item.name}'
  properties: {
    value: item.value
    contentType: item.?contentType ?? 'text/plain'
    tags: tags
  }
}]
