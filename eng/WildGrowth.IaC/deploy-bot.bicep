// =======================================================================
// WildGrowth Bot Deployment
// -----------------------------------------------------------------------
// Module: deploy-bot.bicep
// Description: Deployment file for WildGrowth Bot container app
// Purpose: Orchestrates the deployment of the backend Bot container app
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

@description('The name of the resource group to deploy to')
var location = resourceGroup().location

@description('The name prefix of the resource to deploy')
var prefix = 'loawdg'

@description('The tags to apply to all resources')
var tags = {
  project: prefix
  'managed-by': 'bicep'
  application: 'bot'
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

resource keyVault 'Microsoft.KeyVault/vaults@2024-12-01-preview' existing = {
  name: BuildResourceName(prefix, 'kvt', '001')
}

resource serviceBus 'Microsoft.ServiceBus/namespaces@2025-05-01-preview' existing = {
  name: BuildResourceName(prefix, 'sbn', '001')
}

resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2024-03-01' existing = {
  name: BuildResourceName(prefix, 'ace', '001')
}

// -----------------------------------------------------------------------
// Backend Core
// -----------------------------------------------------------------------

// User assigned identity for the bot container app
module botIdentity './modules/identity.userassigned.module.bicep' = {
  name: 'botIdentityDeploy'
  params: {
    prefix: prefix
    number: '003'
    location: location
    tags: tags
  }
}

// ---- Role assignments for the bot identity ----

module botAppConfigRoleAssignment './modules/rabc/rbac.appconfig.module.bicep' = {
  name: 'botAppConfigRoleAssignmentDeploy'
  params: {
    name: appConfig.name
    principalId: botIdentity.outputs.principalId
    roles: [
      rabcRoles.appconfig['App Configuration Data Reader']
    ]
  }
}

module botContainerRegistryRoleAssignment './modules/rabc/rbac.containerregistry.module.bicep' = {
  name: 'botContainerRegistryRoleAssignmentDeploy'
  params: {
    name: containerRegistry.name
    principalId: botIdentity.outputs.principalId
    roles: [
      rabcRoles.containerregistry['Acr Pull']
    ]
  }
}

module botKeyVaultRoleAssignment './modules/rabc/rbac.keyvault.module.bicep' = {
  name: 'botKeyVaultRoleAssignmentDeploy'
  params: {
    name: keyVault.name
    principalId: botIdentity.outputs.principalId
    roles: [
      rabcRoles.keyvault['Key Vault Secrets User']
    ]
  }
}

module botEventCommandServiceBusRoleAssignment './modules/rabc/rbac.queue.servicebus.module.bicep' = {
  name: 'botEventCommandServiceBusRoleAssignmentDeploy'
  params: {
    serviceBusName: serviceBus.name
    queueName: 'event-command'
    principalId: botIdentity.outputs.principalId
    roles: [
      rabcRoles.servicebus['Azure Service Bus Data Sender']
    ]
  }
}

module botEventNotifyServiceBusRoleAssignment './modules/rabc/rbac.queue.servicebus.module.bicep' = {
  name: 'botEventNotifyServiceBusRoleAssignmentDeploy'
  params: {
    serviceBusName: serviceBus.name
    queueName: 'event-notify'
    principalId: botIdentity.outputs.principalId
    roles: [
      rabcRoles.servicebus['Azure Service Bus Data Receiver']
    ]
  }
}

// Application container containing the Bot
module containerAppBot './modules/containerapp.module.bicep' = {
  name: 'containerAppBotDeploy'
  params: {
    prefix: prefix
    number: '003'
    location: location
    tags: tags
    managedIdentityId: botIdentity.outputs.id
    containerAppEnvironmentId: containerAppEnvironment.id
    // Bot requires single active revision to function properly
    // - multiple revisions would lead to multiple instances responding to the same messages
    activeRevisionsMode: 'Single'
    containerServer: containerRegistry.properties.loginServer
    containerImage: '/wildgrowth/bot:${version}'
    applicationPort: 8080
    // Bot requires at 1 replica to function properly 
    // - if less the bot will not respond to events 
    // - if more it will respond multiple times
    minReplicas: 1
    maxReplicas: 1
    env: [
      {
        name: 'AZURE_TENANT_ID'
        value: subscription().tenantId
      }
      {
        name: 'AZURE_CLIENT_ID'
        value: botIdentity.outputs.clientId
      }
      {
        name: 'AZURE_APP_CONFIG_ENDPOINT'
        value: appConfig.properties.endpoint
      }

      // OpenTelemetry settings
      // OTEL_EXPORTER_OTLP_ENDPOINT and OTEL_EXPORTER_OTLP_PROTOCOL are added automatically by the container environment
      // https://learn.microsoft.com/en-us/azure/container-apps/opentelemetry-agents?tabs=bicep%2Carm-example#environment-variables
      // But we still need to override OTEL_EXPORTER_OTLP_ENDPOINT to remove the `http://` prefix for the go.opentelemetry.io library to work correctly 
      {
        name: 'OTEL_EXPORTER_OTLP_ENDPOINT'
        value: 'k8se-otel.k8se-apps.svc.cluster.local:4317'
      }
      {
        name: 'OTEL_ENABLED'
        value: 'true'
      }
      {
        name: 'OTEL_SERVICE_NAME'
        value: 'wildgrowth-bot'
      }
      {
        name: 'OTEL_SERVICE_VERSION'
        value: version
      }
    ]
    probes: [
      {
        type: 'Startup'
        scheme: 'TCP'
        port: 8080
        period: 10
      }
      {
        type: 'Readiness'
        scheme: 'TCP'
        port: 8081
        period: 120
      }
    ]
  }
}

// Bot configurations
module appConfigBotConfigurations './modules/appconfig.keyvalues.module.bicep' = {
  name: 'appConfigBotConfigurationsDeploy'
  params: {
    appConfigName: appConfig.name
    keysPrefix: 'Bot'
    tags: tags
    configurations: [
      // Discord settings
      {
        name: 'Discord:Token'
        value: '{"uri":"${keyVault.properties.vaultUri}secrets/Discord--Token"}'
        contentType: 'application/vnd.microsoft.appconfig.keyvaultref+json;charset=utf-8'
      }
      {
        name: 'Discord:Prefix'
        value: '!'
      }

      // ServiceBus settings
      {
        name: 'ServiceBus:Endpoint'
        value: '${serviceBus.name}.servicebus.windows.net'
      }
      {
        name: 'ServiceBus:EventCommandQueueName'
        value: 'event-command'
      }
      {
        name: 'ServiceBus:EventNotifyQueueName'
        value: 'event-notify'
      }

      // Health probe settings
      {
        name: 'Health:StartupPort'
        value: '8080'
      }
      {
        name: 'Health:LivenessPort'
        value: '8081'
      }
    ]
  }
}
