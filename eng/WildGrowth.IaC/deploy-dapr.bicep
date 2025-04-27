import { BuildResourceName } from 'functions/core.functions.bicep'

// -----------------------------------------------------------------------
// Parameters and Variables
// -----------------------------------------------------------------------

@description('The name prefix of the resource to deploy')
var prefix = 'loawdg'

// -----------------------------------------------------------------------
// Retrieving existing resources
// -----------------------------------------------------------------------

resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2024-03-01' existing = {
  name: BuildResourceName(prefix, 'ace', '001')
}

resource containerAppBackend 'Microsoft.App/containerApps@2024-03-01' existing = {
  name: BuildResourceName(prefix, 'aca', '001')
}

// -----------------------------------------------------------------------
// Dapr Components
// -----------------------------------------------------------------------

module resetCronDaprComponent1 './components/dapr.cron.component.bicep' = {
  name: 'cronDaprComponent1Deploy'
  params: {
    name: 'reset-tracker-trigger-1'
    containerAppEnvironmentName: containerAppEnvironment.name
    schedule: '30 * * * * *' // every 30s
    endpoint: '/api/jobs/cron'
    additionalMetadata: [
      {
        name: 'httpMetadata.headers.Loawdg-Dapr-Api-Key'
        value: 'my-test-api-key'
      }
    ]
    appIds: [
      containerAppBackend.properties.configuration.dapr.appId
    ]
  }
}

module resetCronDaprComponent2 './components/dapr.cron.component.bicep' = {
  name: 'cronDaprComponent2Deploy'
  params: {
    name: 'reset-tracker-trigger-2'
    containerAppEnvironmentName: containerAppEnvironment.name
    schedule: '30 * * * * *' // every 30s
    endpoint: '/jobs/cron'
    additionalMetadata: [
      {
        name: 'httpMetadata.headers.Loawdg-Dapr-Api-Key'
        value: 'my-test-api-key'
      }
    ]
    appIds: [
      containerAppBackend.properties.configuration.dapr.appId
    ]
  }
}

module resetCronDaprComponent3 './components/dapr.cron.component.bicep' = {
  name: 'cronDaprComponent3Deploy'
  params: {
    name: 'reset-tracker-trigger-3'
    containerAppEnvironmentName: containerAppEnvironment.name
    schedule: '30 * * * * *' // every 30s
    endpoint: '/cron'
    additionalMetadata: [
      {
        name: 'httpMetadata.headers.Loawdg-Dapr-Api-Key'
        value: 'my-test-api-key'
      }
    ]
    appIds: [
      containerAppBackend.properties.configuration.dapr.appId
    ]
  }
}
