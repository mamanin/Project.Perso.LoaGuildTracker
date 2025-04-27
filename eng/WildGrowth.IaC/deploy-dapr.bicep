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

module resetCronDaprComponent './components/dapr.cron.component.bicep' = {
  name: 'cronDaprComponentDeploy'
  params: {
    name: 'reset-tracker-trigger'
    containerAppEnvironmentName: containerAppEnvironment.name
    schedule: '30 * * * * *' // every 30s
    additionalMetadata: [
      {
        name: 'httpMetadata.headers.Loawdg-Dapr-Api-Key'
        value: 'my-test-api-key'
      }
      {
        name: 'logLevel'
        value: 'debug'
      }
    ]
    appIds: [
      containerAppBackend.properties.configuration.dapr.appId
    ]
  }
}
