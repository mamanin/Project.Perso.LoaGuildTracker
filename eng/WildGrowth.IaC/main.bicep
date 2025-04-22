// =======================================================================
// WildGrowth Main Infrastructure Deployment
// -----------------------------------------------------------------------
// Module: main.bicep
// Description: Main deployment file for WildGrowth application infrastructure
// Purpose: Orchestrates the deployment of all Azure resources required for
//          the WildGrowth application.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { rabcRoles } from './constants/rbac.role.constants.bicep'

// -----------------------------------------------------------------------
// Parameters and Variables
// -----------------------------------------------------------------------

@description('The name of the Azure B2C tenant.')
param b2cName string

@description('The id of the Azure B2C tenant.')
param tenantId string

@description('The client id of the Azure B2C user flow used by the backend.')
param backendClientId string

@description('The client id of the Azure B2C user flow used by the frontend.')
param frontendClientId string

@description('The policy id of the Azure B2C user flow.')
param signUpSignInPolicyId string

@description('The name of the resource group to deploy to.')
var location = resourceGroup().location

@description('The name prefix of the resource to deploy.')
var prefix = 'loawdg'

@description('The tags to apply to all resources.')
var tags = {
  application: prefix
  'managed-by': 'bicep'
}

// -----------------------------------------------------------------------
// Monitoring & Logging
// -----------------------------------------------------------------------

// Log Analytics workspace for centralized logging and monitoring
module logAnalytics './modules/loganalytics.module.bicep' = {
  name: 'logAnalyticsDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
  }
}

// Application Insights for application performance monitoring
module appInsights './modules/appinsights.module.bicep' = {
  name: 'appInsightsDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
    workspaceId: logAnalytics.outputs.id
  }
}

// -----------------------------------------------------------------------
// Application Support Infrastructure
// -----------------------------------------------------------------------

// Key Vault for storing application secrets and certificates
module keyVault './modules/keyvault.module.bicep' = {
  name: 'keyVaultDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
  }
}

// Key Vault Secrets
module keyVaultSecrets './modules/keyvault.secrets.module.bicep' = {
  name: 'keyVaultSecretsDeploy'
  params: {
    keyVaultName: keyVault.outputs.name
    tags: tags
    secrets: [
      {
        name: 'B2cAuthentication--TenantId'
        value: tenantId
      }
      {
        name: 'B2cAuthentication--BackendClientId'
        value: backendClientId
      }
      {
        name: 'B2cAuthentication--FrontendClientId'
        value: frontendClientId
      }
      {
        name: 'AppInsights--ConnectionString'
        value: appInsights.outputs.connectionString
      }
    ]
  }
}

// App Configuration for centralized application settings and feature flags
module appConfig './modules/appconfig.module.bicep' = {
  name: 'appConfigDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
    sku: 'Standard'
  }
}

// Container Registry for storing and managing Docker container images
module containerRegistry './modules/containerregistry.module.bicep' = {
  name: 'containerRegistryDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
    sku: 'Basic'
  }
}

// Managed environment for hosting container apps
module containerAppEnvironment './modules/containerappenv.module.bicep' = {
  name: 'containerAppEnvironmentDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
    logAnalyticsWorkspaceId: logAnalytics.outputs.customerId
  }
}

// -----------------------------------------------------------------------
// Storage Resources
// -----------------------------------------------------------------------

// Storage Account for blob storage and table storage
module storageAccount './modules/storageaccount.module.bicep' = {
  name: 'storageAccountDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
    skuName: 'Standard_LRS'
    blobPublicAccess: true
  }
}

// Storage Account Tables for structured data storage
module storageAccountTables './modules/storageaccount.tables.module.bicep' = {
  name: 'storageAccountTablesDeploy'
  params: {
    storageAccountName: storageAccount.outputs.name
    tableNames: [ // TODO - refacto based with the key values in appConfig
      'UserAccessRoles'
      'GuildCharacterRegistrations'
      'UserCharacterRegistrations'
      'UserGuildRegistrations'
      'GuildSharedCodes'
    ]
  }
}

// Storage Account Blob containers for file storage
module storageAccountBlobs './modules/storageaccount.blobs.module.bicep' = {
  name: 'storageAccountBlobsDeploy'
  params: {
    storageAccountName: storageAccount.outputs.name
    containerNames: [
      'classes-images'
      'classes-icons'
    ]
    defaultPublicAccess: 'Blob'
  }
}

// Cosmos DB Account for NoSQL document storage
module cosmosDb './modules/cosmos.module.bicep' = {
  name: 'cosmosDbDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
  }
}

// Cosmos DB Database for WildGrowth application
module cosmosDatabase './modules/cosmos.database.module.bicep' = {
  name: 'cosmosDatabaseDeploy'
  params: {
    cosmosDbAccountName: cosmosDb.outputs.name
    databaseName: 'WildGrowth'
    throughput: 2000
  }
}

// Cosmos DB Containers for storing different types of documents
module cosmosContainers './modules/cosmos.containers.module.bicep' = {
  name: 'cosmosContainersDeploy'
  params: {
    cosmosDbAccountName: cosmosDb.outputs.name
    databaseName: cosmosDatabase.outputs.name
    containers: [
      {
        name: 'AppData'
        partitionKey: '/DocumentId'
        throughput: 1000
      }
      {
        name: 'Configurations'
        partitionKey: '/Type'
        throughput: 1000
      }
    ]
  }
}

// -----------------------------------------------------------------------
// Real-time Communication
// -----------------------------------------------------------------------

// Web PubSub for real-time messaging between clients
module webPubSub './modules/webpubsub.module.bicep' = {
  name: 'webPubSubDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
  }
}

// Service Bus namespace for asynchronous messaging between services
module serviceBus './modules/servicebus.module.bicep' = {
  name: 'serviceBusDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
    sku: 'Basic'
  }
}

// Service Bus queues for message handling
module serviceBusQueues './modules/servicebus.queues.module.bicep' = {
  name: 'serviceBusQueuesDeploy'
  params: {
    serviceBusName: serviceBus.outputs.name
    queues: [
      {
        name: 'character-reset'
      }
    ]
  }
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
    tags: union(tags, { application: 'api' })
  }
}

// ---- Role assignments for the backend identity ----

module backendAppConfigRoleAssignment './modules/rabc/rbac.appconfig.module.bicep' = {
  name: 'backendAppConfigRoleAssignmentDeploy'
  params: {
    name: appConfig.outputs.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.appconfig['App Configuration Data Reader']
    ]
  }
}

module backendContainerRegistryRoleAssignment './modules/rabc/rbac.containerregistry.module.bicep' = {
  name: 'backendContainerRegistryRoleAssignmentDeploy'
  params: {
    name: containerRegistry.outputs.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.containerregistry['Acr Pull']
    ]
  }
}

module backendCosmosRoleAssignment './modules/rabc/rbac.cosmos.module.bicep' = {
  name: 'backendCosmosRoleAssignmentDeploy'
  params: {
    name: cosmosDb.outputs.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.cosmos['Cosmos DB Built-in Data Contributor']
    ]
  }
}

module backendKeyVaultRoleAssignment './modules/rabc/rbac.keyvault.module.bicep' = {
  name: 'backendKeyVaultRoleAssignmentDeploy'
  params: {
    name: keyVault.outputs.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.keyvault['Key Vault Secrets User']
    ]
  }
}

module backendServiceBusRoleAssignment './modules/rabc/rbac.servicebus.module.bicep' = {
  name: 'backendServiceBusRoleAssignmentDeploy'
  params: {
    name: serviceBus.outputs.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.servicebus['Azure Service Bus Data Sender']
      rabcRoles.servicebus['Azure Service Bus Data Receiver']
    ]
  }
}

module backendStorageAccountRoleAssignment './modules/rabc/rbac.storageaccount.module.bicep' = {
  name: 'backendStorageAccountRoleAssignmentDeploy'
  params: {
    name: storageAccount.outputs.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.storageaccount['Storage Blob Data Reader']
      rabcRoles.storageaccount['Storage Table Data Contributor']
    ]
  }
}

module backendWebPubSubRoleAssignment './modules/rabc/rbac.webpubsub.module.bicep' = {
  name: 'backendWebPubSubRoleAssignmentDeploy'
  params: {
    name: webPubSub.outputs.name
    principalId: backendIdentity.outputs.principalId
    roles: [
      rabcRoles.webpubsub['SignalR/Web PubSub Contributor']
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
    tags: union(tags, { application: 'api' })
    managedIdentityId: backendIdentity.outputs.id
    containerAppEnvironmentId: containerAppEnvironment.outputs.id
    containerServer: containerRegistry.outputs.loginServer
    containerImage: '/wildgrowth/api:latest'
    env: [] // TODO
    probes: [
      {
        type: 'Startup'
        path: '/healthz/startup'
      }
      {
        type: 'Readiness'
        path: '/healthz/readiness'
      }
      {
        type: 'Liveness'
        path: '/healthz/liveness'
      }
    ]
  }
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
    tags: union(tags, { application: 'client' })
  }
}

// ---- Role assignments for the frontend identity ----

module frontendContainerRegistryRoleAssignment './modules/rabc/rbac.containerregistry.module.bicep' = {
  name: 'frontendContainerRegistryRoleAssignmentDeploy'
  params: {
    name: containerRegistry.outputs.name
    principalId: frontendIdentity.outputs.principalId
    roles: [
      rabcRoles.containerregistry['Acr Pull']
    ]
  }
}

module frontendWebPubSubRoleAssignment './modules/rabc/rbac.webpubsub.module.bicep' = {
  name: 'frontendWebPubSubRoleAssignmentDeploy'
  params: {
    name: webPubSub.outputs.name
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
    tags: union(tags, { application: 'client' })
    managedIdentityId: frontendIdentity.outputs.id
    containerAppEnvironmentId: containerAppEnvironment.outputs.id
    containerServer: containerRegistry.outputs.loginServer
    containerImage: '/wildgrowth/client:latest'
  }
}

// -----------------------------------------------------------------------
// Configuration and Key-Value Pairs
// -----------------------------------------------------------------------

// Api configurations
module appConfigBackendConfigurations './modules/appconfig.keyvalues.module.bicep' = {
  name: 'appConfigBackendConfigurationsDeploy'
  params: {
    appConfigName: appConfig.outputs.name
    tags: union(tags, { application: 'api' })
    configurations: [
      // B2cAuthentication settings
      {
        name: 'Api:B2cAuthentication:Instance'
        value: 'https://${b2cName}.b2clogin.com'
      }
      {
        name: 'Api:B2cAuthentication:TenantId'
        value: '@Microsoft.KeyVault(SecretUri=${keyVault.outputs.uri}/secrets/B2cAuthentication--TenantId)'
      }
      {
        name: 'Api:B2cAuthentication:Domain'
        value: '${b2cName}.onmicrosoft.com'
      }
      {
        name: 'Api:B2cAuthentication:SignUpSignInPolicyId'
        value: signUpSignInPolicyId
      }
      {
        name: 'Api:B2cAuthentication:ClientId'
        value: '@Microsoft.KeyVault(SecretUri=${keyVault.outputs.uri}/secrets/B2cAuthentication--BackendClientId)'
      }
      
      // WebPubSub settings
      {
        name: 'Api:WebPubSub:Endpoint'
        value: 'https://${webPubSub.outputs.hostName}'
      }
      {
        name: 'Api:WebPubSub:Hub'
        value: 'GuildTrackerHub'
      }
      
      // TableStorage settings
      {
        name: 'Api:TableStorage:Endpoint'
        value: storageAccount.outputs.tablesEnpoint
      }
      {
        name: 'Api:TableStorage:UserAccessRolesTableName'
        value: 'UserAccessRoles'
      }
      {
        name: 'Api:TableStorage:GuildCharacterRegistrationsTableName'
        value: 'GuildCharacterRegistrations'
      }
      {
        name: 'Api:TableStorage:UserCharacterRegistrationsTableName'
        value: 'UserCharacterRegistrations'
      }
      {
        name: 'Api:TableStorage:UserGuildRegistrationsTableName'
        value: 'UserGuildRegistrations'
      }
      {
        name: 'Api:TableStorage:GuildSharedCodesTableName'
        value: 'GuildSharedCodes'
      }
      
      // CosmosDB settings
      {
        name: 'Api:CosmosDB:Endpoint'
        value: cosmosDb.outputs.endpoint
      }
      {
        name: 'Api:CosmosDB:DatabaseName'
        value: cosmosDatabase.outputs.name
      }
      {
        name: 'Api:CosmosDB:ConfigurationContainerName'
        value: 'Configurations'
      }
      {
        name: 'Api:CosmosDB:DataContainerName'
        value: 'AppData'
      }
      
      // Client settings
      {
        name: 'Api:Application:ClientAppUrl'
        value: 'https://${containerAppFrontend.outputs.fqdn}' // TODO - ?
      }
      
      // ApplicationInsights settings
      {
        name: 'Api:ApplicationInsights:ConnectionString'
        value: '@Microsoft.KeyVault(SecretUri=${keyVault.outputs.uri}/secrets/AppInsights--ConnectionString)' // TODO
      }

      // Api sentinel settings
      {
        name: 'Api:Settings:Sentinel'
        value: guid(uniqueString(resourceGroup().id, deployment().name))
      }
    ]
  }
}
