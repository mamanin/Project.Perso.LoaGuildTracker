import { AppConfigKeyValueType } from '../types/appconfig.keyvalue.type.bicep'

@description('The name of the Dapr cron binding component')
param name string

@description('The Container App Environment name')
param containerAppEnvironmentName string

@description('The cron schedule expression')
param schedule string = '0 0 * * *' // Default: daily at midnight

@description('The cron schedule expression')
param endpoint string

@description('The additional metadata for the Dapr component')
param additionalMetadata AppConfigKeyValueType[] = []

@description('The IDs of the apps that will use this component')
param appIds string[]

resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2024-03-01' existing = {
  name: containerAppEnvironmentName
}

resource cron 'Microsoft.App/managedEnvironments/daprComponents@2024-03-01' = {
  name: name
  parent: containerAppEnvironment
  properties: {
    componentType: 'bindings.cron'
    version: 'v1'
    metadata: concat([
      {
        name: 'schedule'
        value: schedule
      }
      {
        name: 'direction'
        value: 'input'
      }
      {
        name: 'route'
        value: endpoint
      }
    ], additionalMetadata)
    scopes: appIds
  }
}

output id string = cron.id
output name string = cron.name
