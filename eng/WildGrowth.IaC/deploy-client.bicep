import { rabcRoles } from './constants/rbac.role.constants.bicep'
import { BuildResourceName } from 'functions/core.functions.bicep'

// -----------------------------------------------------------------------
// Parameters and Variables
// -----------------------------------------------------------------------

@description('The version of the application to deploy.')
param version string

@description('The name of the resource group to deploy to.')
var location = resourceGroup().location

@description('The name prefix of the resource to deploy.')
var prefix = 'loawdg'

@description('The tags to apply to all resources.')
var tags = {
  project: prefix
  'managed-by': 'bicep'
  application: 'client'
}

// -----------------------------------------------------------------------
// Retrieving existing resources
// -----------------------------------------------------------------------

resource appConfig 'Microsoft.AppConfiguration/configurationStores@2024-05-01' existing = {
  name: BuildResourceName(prefix, 'cfg', '001')
}

resource containerRegistry 'Microsoft.ContainerRegistry/registries@2023-07-01' existing = {
  name: BuildResourceName(prefix, 'acr', '001')
}

resource webPubSub 'Microsoft.SignalRService/webPubSub@2024-03-01' existing = {
  name: BuildResourceName(prefix, 'wps', '001')
}

resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2024-03-01' existing = {
  name: BuildResourceName(prefix, 'ace', '001')
}

// -----------------------------------------------------------------------
// Frontend Core
// -----------------------------------------------------------------------

// User assigned identity for the frontend container app
module frontendIdentity './modules/identity.userassigned.module.bicep' = {
  name: 'frontendIdentityDeploy'
  params: {
    prefix: prefix
    number: '002'
    location: location
    tags: tags
  }
}

// ---- Role assignments for the frontend identity ----

module frontendContainerRegistryRoleAssignment './modules/rabc/rbac.containerregistry.module.bicep' = {
  name: 'frontendContainerRegistryRoleAssignmentDeploy'
  params: {
    name: containerRegistry.name
    principalId: frontendIdentity.outputs.principalId
    roles: [
      rabcRoles.containerregistry['Acr Pull']
    ]
  }
}

module frontendWebPubSubRoleAssignment './modules/rabc/rbac.webpubsub.module.bicep' = {
  name: 'frontendWebPubSubRoleAssignmentDeploy'
  params: {
    name: webPubSub.name
    principalId: frontendIdentity.outputs.principalId
    roles: [
      rabcRoles.webpubsub['SignalR/Web PubSub Contributor']
    ]
  }
}

// Application container containing the client
module containerAppFrontend './modules/containerapp.module.bicep' = {
  name: 'containerAppFrontendDeploy'
  params: {
    prefix: prefix
    number: '002'
    location: location
    tags: tags
    managedIdentityId: frontendIdentity.outputs.id
    containerAppEnvironmentId: containerAppEnvironment.id
    containerServer: containerRegistry.properties.loginServer
    containerImage: '/wildgrowth/client:${version}'
  }
}

// Api configurations
module appConfigBackendConfigurations './modules/appconfig.keyvalues.module.bicep' = {
  name: 'appConfigBackendConfigurationsDeploy'
  params: {
    appConfigName: appConfig.name
    tags: tags
    app: 'Api'
    configurations: [
      // Register the client app with the backend to set cors
      {
        name: 'Application:ClientAppUrl'
        value: 'https://${containerAppFrontend.outputs.fqdn}'
      }
    ]
  }
}
