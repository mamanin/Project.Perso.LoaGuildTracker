// =======================================================================
// WildGrowth API Deployment
// -----------------------------------------------------------------------
// Module: deploy-api.bicep
// Description: Deployment file for WildGrowth API container app
// Purpose: Orchestrates the deployment of the backend API container app
//          and its associated services and configurations.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { rabcRoles } from './constants/rbac.role.constants.bicep'
import { sqlrabcRoles } from './constants/sqlrbac.role.constants.bicep'
import { BuildResourceName } from 'functions/core.functions.bicep'

// -----------------------------------------------------------------------
// Parameters and Variables
// -----------------------------------------------------------------------

@description('The version of the application to deploy')
param version string

@description('The name of the Azure B2C tenant')
param b2cName string

@description('The policy id of the Azure B2C user flow')
param signUpSignInPolicyId string

@description('The name of the resource group to deploy to')
var location = resourceGroup().location

@description('The name prefix of the resource to deploy')
var prefix = 'loawdg'

@description('The tags to apply to all resources')
var tags = {
  project: prefix
  'managed-by': 'bicep'
  application: 'api'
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

resource cosmosDb 'Microsoft.DocumentDB/databaseAccounts@2025-05-01-preview' existing = {
  name: BuildResourceName(prefix, 'cdb', '001')
}

resource database 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2025-05-01-preview' existing = {
  parent: cosmosDb
  name: 'WildGrowth'
}

resource configurationsContainer 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2025-05-01-preview' existing = {
  parent: database
  name: 'Configurations'
}

resource appDataContainer 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2025-05-01-preview' existing = {
  parent: database
  name: 'AppData'
}

resource keyVault 'Microsoft.KeyVault/vaults@2024-12-01-preview' existing = {
  name: BuildResourceName(prefix, 'kvt', '001')
}

resource serviceBus 'Microsoft.ServiceBus/namespaces@2025-05-01-preview' existing = {
  name: BuildResourceName(prefix, 'sbn', '001')
}

resource storageAccount 'Microsoft.Storage/storageAccounts@2025-01-01' existing = {
  name: BuildResourceName(prefix, 'sto', '001')
}

resource webPubSub 'Microsoft.SignalRService/webPubSub@2025-01-01-preview' existing = {
  name: BuildResourceName(prefix, 'wps', '001')
}

resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2024-03-01' existing = {
  name: BuildResourceName(prefix, 'ace', '001')
}

// -----------------------------------------------------------------------
// Backend Core
// -----------------------------------------------------------------------

// User assigned identity for the backend container app
module backendIdentity './modules/identity.userassigned.module.bicep' = {
  name: 'backendIdentityDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
  }
}

// ---- Role assignments for the backend identity ----

module backendAppConfigRoleAssignment './modules/rabc/rbac.appconfig.module.bicep' = {
  name: 'backendAppConfigRoleAssignmentDeploy'
  params: {
    name: appConfig.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.appconfig['App Configuration Data Reader']
    ]
  }
}

module backendContainerRegistryRoleAssignment './modules/rabc/rbac.containerregistry.module.bicep' = {
  name: 'backendContainerRegistryRoleAssignmentDeploy'
  params: {
    name: containerRegistry.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.containerregistry['Acr Pull']
    ]
  }
}

module backendCosmosRoleAssignment './modules/rabc/rbac.cosmos.module.bicep' = {
  name: 'backendCosmosRoleAssignmentDeploy'
  params: {
    name: cosmosDb.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.cosmos['Cosmos DB Account Reader Role']
    ]
  }
}

module backendCosmosSqlConfigurationsRoleAssignment './modules/rabc/sqlrbac.cosmos.module.bicep' = {
  name: 'backendCosmosSqlConfigurationsRoleAssignmentDeploy'
  params: {
    accountName: cosmosDb.name
    databaseName: database.name
    containerName: configurationsContainer.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      sqlrabcRoles.cosmos['Cosmos DB Built-in Data Reader']
    ]
  }
}

module backendCosmosSqlAppDataRoleAssignment './modules/rabc/sqlrbac.cosmos.module.bicep' = {
  name: 'backendCosmosSqlAppDataRoleAssignmentDeploy'
  params: {
    accountName: cosmosDb.name
    databaseName: database.name
    containerName: appDataContainer.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      sqlrabcRoles.cosmos['Cosmos DB Built-in Data Contributor']
    ]
  }
}

module backendKeyVaultRoleAssignment './modules/rabc/rbac.keyvault.module.bicep' = {
  name: 'backendKeyVaultRoleAssignmentDeploy'
  params: {
    name: keyVault.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.keyvault['Key Vault Crypto User']
      rabcRoles.keyvault['Key Vault Secrets User']
    ]
  }
}

module backendCharacterTrackerResetServiceBusRoleAssignment './modules/rabc/rbac.queue.servicebus.module.bicep' = {
  name: 'backendCharacterTrackerResetServiceBusRoleAssignmentDeploy'
  params: {
    serviceBusName: serviceBus.name
    queueName: 'characters-tracker-reset'
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.servicebus['Azure Service Bus Data Sender']
      rabcRoles.servicebus['Azure Service Bus Data Receiver']
    ]
  }
}

module backendEventManagerServiceBusRoleAssignment './modules/rabc/rbac.queue.servicebus.module.bicep' = {
  name: 'backendEventManagerServiceBusRoleAssignmentDeploy'
  params: {
    serviceBusName: serviceBus.name
    queueName: 'event-manager'
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.servicebus['Azure Service Bus Data Sender']
      rabcRoles.servicebus['Azure Service Bus Data Receiver']
    ]
  }
}

module backendEventCommandServiceBusRoleAssignment './modules/rabc/rbac.queue.servicebus.module.bicep' = {
  name: 'backendEventCommandServiceBusRoleAssignmentDeploy'
  params: {
    serviceBusName: serviceBus.name
    queueName: 'event-command'
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.servicebus['Azure Service Bus Data Receiver']
    ]
  }
}

module backendEventNotifyServiceBusRoleAssignment './modules/rabc/rbac.queue.servicebus.module.bicep' = {
  name: 'backendEventNotifyServiceBusRoleAssignmentDeploy'
  params: {
    serviceBusName: serviceBus.name
    queueName: 'event-notify'
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.servicebus['Azure Service Bus Data Sender']
    ]
  }
}

module backendStorageAccountRoleAssignment './modules/rabc/rbac.storageaccount.module.bicep' = {
  name: 'backendStorageAccountRoleAssignmentDeploy'
  params: {
    name: storageAccount.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.storageaccount['Storage Blob Data Contributor']
      rabcRoles.storageaccount['Storage Table Data Contributor']
    ]
  }
}

module backendWebPubSubRoleAssignment './modules/rabc/rbac.webpubsub.module.bicep' = {
  name: 'backendWebPubSubRoleAssignmentDeploy'
  params: {
    name: webPubSub.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.webpubsub['Web PubSub Service Owner']
    ]
  }
}

// Application container containing the API
module containerAppBackend './modules/containerapp.module.bicep' = {
  name: 'containerAppBackendDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
    managedIdentityId: backendIdentity.outputs.id
    containerAppEnvironmentId: containerAppEnvironment.id
    // Api requires single active revision to function properly
    // - multiple revisions would lead to multiple instances receiving messages from queues with different states
    activeRevisionsMode: 'Single'
    containerServer: containerRegistry.properties.loginServer
    containerImage: '/wildgrowth/api:${version}'
    applicationPort: 8080
    // Jobs and queue subscriptions require at least 1 replica to be running
    minReplicas: 1
    env: [
      {
        name: 'AZURE_TENANT_ID'
        value: subscription().tenantId
      }
      {
        name: 'AZURE_CLIENT_ID'
        value: backendIdentity.outputs.clientId
      }
      {
        name: 'AppConfig__Endpoint'
        value: appConfig.properties.endpoint
      }
    ]
    probes: [
      {
        type: 'Startup'
        scheme: 'HTTP'
        path: '/healthz/startup'
        period: 10
      }
      {
        type: 'Liveness'
        scheme: 'HTTP'
        path: '/healthz/liveness'
        period: 60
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
      // ApplicationInsights settings
      {
        name: 'ApplicationInsights:ConnectionString'
        value: '{"uri":"${keyVault.properties.vaultUri}secrets/AppInsights--ConnectionString"}'
        contentType: 'application/vnd.microsoft.appconfig.keyvaultref+json;charset=utf-8'
      }

      // B2cAuthentication settings
      {
        name: 'B2cAuthentication:Instance'
        value: 'https://${b2cName}.b2clogin.com'
      }
      {
        name: 'B2cAuthentication:TenantId'
        value: '{"uri":"${keyVault.properties.vaultUri}secrets/B2cAuthentication--TenantId"}'
        contentType: 'application/vnd.microsoft.appconfig.keyvaultref+json;charset=utf-8'
      }
      {
        name: 'B2cAuthentication:Domain'
        value: '${b2cName}.onmicrosoft.com'
      }
      {
        name: 'B2cAuthentication:SignUpSignInPolicyId'
        value: signUpSignInPolicyId
      },      {
        name: 'B2cAuthentication:ClientId'
        value: '{"uri":"${keyVault.properties.vaultUri}secrets/B2cAuthentication--BackendClientId"}'
        contentType: 'application/vnd.microsoft.appconfig.keyvaultref+json;charset=utf-8'
      }

      // WebPubSub settings
      {
        name: 'WebPubSub:Endpoint'
        value: 'https://${webPubSub.properties.hostName}'
      }
      {
        name: 'WebPubSub:Hub'
        value: 'GuildTrackerHub'
      }

      // ServiceBus settings
      {
        name: 'ServiceBus:Endpoint'
        value: serviceBus.properties.serviceBusEndpoint
      }
      {
        name: 'ServiceBus:CharactersTrackerResetQueueName'
        value: 'characters-tracker-reset'
      }
      {
        name: 'ServiceBus:EventNotificationQueueName'
        value: 'event-notify'
      }
      {
        name: 'ServiceBus:EventCommandQueueName'
        value: 'event-command'
      }

      // TableStorage settings
      {
        name: 'TableStorage:Endpoint'
        value: storageAccount.properties.primaryEndpoints.table
      }
      {
        name: 'TableStorage:UserAccessRolesTableName'
        value: 'UserAccessRoles'
      }
      {
        name: 'TableStorage:GuildCharacterTableName'
        value: 'GuildCharacterRegistrations'
      }
      {
        name: 'TableStorage:UserCharacterTableName'
        value: 'UserCharacterRegistrations'
      }
      {
        name: 'TableStorage:UserGuildTableName'
        value: 'UserGuildRegistrations'
      }
      {
        name: 'TableStorage:GuildSharedCodesTableName'
        value: 'GuildSharedCodes'
      }
      {
        name: 'TableStorage:GuildEventTableName'
        value: 'GuildEventRegistrations'
      }
      {
        name: 'TableStorage:EntityDiscordTableName'
        value: 'EntityDiscordRegistrations'
      }
      {
        name: 'TableStorage:EntityAuditTrailsTableName'
        value: 'EntityAuditTrails'
      }
      {
        name: 'TableStorage:JobExecutionLocksTableName'
        value: 'JobExecutionLocks'
      }

      // CosmosDB settings
      {
        name: 'CosmosDB:Endpoint'
        value: cosmosDb.properties.documentEndpoint
      }
      {
        name: 'CosmosDB:DatabaseName'
        value: 'WildGrowth'
      }
      {
        name: 'CosmosDB:ConfigurationContainerName'
        value: 'Configurations'
      }
      {
        name: 'CosmosDB:DataContainerName'
        value: 'AppData'
      }

      // Data Protection settings
      {
        name: 'DataProtection:BlobStorageUri'
        value: '${storageAccount.properties.primaryEndpoints.blob}data-protection-keys/api-key-file'
      }
      {
        name: 'DataProtection:KeyVaultKeyUri'
        value: '${keyVault.properties.vaultUri}keys/data-protection-key'
      }
    ]
  }
}
