// =======================================================================
// WildGrowth Client Deployment
// -----------------------------------------------------------------------
// Module: deploy-client.bicep
// Description: Deployment file for WildGrowth client container app
// Purpose: Orchestrates the deployment of the frontend client container app
//          and its associated services and configurations.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { rabcRoles } from './constants/rbac.role.constants.bicep'
import { BuildResourceName } from 'functions/core.functions.bicep'

// -----------------------------------------------------------------------
// Parameters and Variables
// -----------------------------------------------------------------------

@description('The version of the application to deploy')
param version string

@description('The B2C authentication name')
param b2cAuthenticationName string

@description('The B2C authentication frontend client ID')
param b2cAuthenticationFrontendClientId string

@description('The B2C authentication sign up sign in policy ID')
param b2cAuthenticationDiscordPolicy string

@description('The name of the resource group to deploy to')
var location = resourceGroup().location

@description('The name prefix of the resource to deploy')
var prefix = 'loawdg'

@description('The tags to apply to all resources')
var tags = {
  project: prefix
  'managed-by': 'bicep'
  application: 'client'
}

// -----------------------------------------------------------------------
// Retrieving existing resources
// -----------------------------------------------------------------------

resource appConfig 'Microsoft.AppConfiguration/configurationStores@2025-02-01-preview' existing = {
  name: BuildResourceName(prefix, 'cfg', '001')
}

resource containerRegistry 'Microsoft.ContainerRegistry/registries@2025-05-01-preview' existing = {
  name: BuildResourceName(prefix, 'acr', '001')
}

resource webPubSub 'Microsoft.SignalRService/webPubSub@2025-01-01-preview' existing = {
  name: BuildResourceName(prefix, 'wps', '001')
}

resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2024-03-01' existing = {
  name: BuildResourceName(prefix, 'ace', '001')
}

resource containerAppBackend 'Microsoft.App/containerApps@2025-02-02-preview' existing = {
  name: BuildResourceName(prefix, 'aca', '001')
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
    // Client has a single active revision to match api behavior
    activeRevisionsMode: 'Single'
    containerServer: containerRegistry.properties.loginServer
    containerImage: '/wildgrowth/client:${version}'
    applicationPort: 80
    minReplicas: 1
    env:[
      // Backend url
      {
        name: 'WILDGROWTH_APP_API_URL'
        value: 'https://${containerAppBackend.properties.configuration.ingress.fqdn}/api'
      }
      
      // B2cAuthentication settings
      {
        name: 'WILDGROWTH_APP_AUTH_CLIENT_ID'
        value: b2cAuthenticationFrontendClientId
      }
      {
        name: 'WILDGROWTH_APP_AUTH_DOMAIN'
        value: '${b2cAuthenticationName}.b2clogin.com'
      }
      {
        name: 'WILDGROWTH_APP_AUTH_DISCORD_POLICY'
        value: b2cAuthenticationDiscordPolicy
      }
      {
        name: 'WILDGROWTH_APP_AUTH_BASE_SCOPE_URL'
        value: 'https://${b2cAuthenticationName}.onmicrosoft.com/api'
      }
      {
        name: 'WILDGROWTH_APP_AUTH_AUTHORITY'
        value: 'https://${b2cAuthenticationName}.b2clogin.com/${b2cAuthenticationName}.onmicrosoft.com/${b2cAuthenticationDiscordPolicy}'
      }
    ]
    probes: [
      {
        type: 'Liveness'
        scheme: 'HTTP'
        path: '/healthz/liveness'
        period: 300
      }
    ]
  }
}

// Api configurations
module appConfigBackendConfigurations './modules/appconfig.keyvalues.module.bicep' = {
  name: 'appConfigBackendConfigurationsDeploy'
  params: {
    appConfigName: appConfig.name
    keysPrefix: 'Api'
    tags: tags
    configurations: [
      // Register the client app with the backend to set cors
      {
        name: 'ClientApp:Endpoint'
        value: '["https://${containerAppFrontend.outputs.fqdn}"]'
        contentType: 'application/json'
      }
    ]
  }
}
