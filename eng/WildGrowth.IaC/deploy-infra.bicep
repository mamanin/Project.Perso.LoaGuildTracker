// =======================================================================
// WildGrowth Main Infrastructure Deployment
// -----------------------------------------------------------------------
// Module: deploy-infra.bicep
// Description: Main deployment file for WildGrowth application infrastructure
// Purpose: Orchestrates the deployment of all Azure resources required for
//          the WildGrowth application.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

// -----------------------------------------------------------------------
// Parameters and Variables
// -----------------------------------------------------------------------

@description('The id of the Azure B2C tenant')
param tenantId string

@description('The client id of the Azure B2C user flow used by the backend')
param backendClientId string

@description('The client id of the Azure B2C user flow used by the frontend')
param frontendClientId string

@description('The Discord bot token for the WildGrowth bot')
param discordToken string

@description('The name of the resource group to deploy to')
var location = resourceGroup().location

@description('The name prefix of the resource to deploy')
var prefix = 'loawdg'

@description('The tags to apply to all resources')
var tags = {
  project: prefix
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

// App Configuration for centralized application settings and feature flags
module appConfig './modules/appconfig.module.bicep' = {
  name: 'appConfigDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
    sku: 'Developer'
  }
}

// Key Vault for storing application secrets and certificates
module keyVault './modules/keyvault.module.bicep' = {
  name: 'keyVaultDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
    accessPolicies: [
      {
        objectId: subscription().subscriptionId
        permissions: {
          secrets: ['get', 'list']
        }
      }
    ]
  }
}

// Key Vault Keys for encryption
module keyVaultKeys './modules/keyvault.keys.module.bicep' = {
  name: 'keyVaultKeysDeploy'
  params: {
    keyVaultName: keyVault.outputs.name
    tags: tags
    keys: [
      {
        name: 'data-protection-key'
        type: 'RSA'
        size: 2048
        ops: [
          'encrypt'
          'decrypt'
          'wrapKey'
          'unwrapKey'
        ]
      }
    ]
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
      {
        name: 'Discord--Token'
        value: discordToken
      }
    ]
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
    logAnalyticsWorkspaceName: logAnalytics.outputs.name
    enableOTelEndpoints: true
    appInsightsConnectionString: appInsights.outputs.connectionString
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
    tableNames: [
      'UserAccessRoles'
      'GuildCharacterRegistrations'
      'UserCharacterRegistrations'
      'UserGuildRegistrations'
      'EntityDiscordRegistrations'
      'GuildSharedCodes'
      'EntityAuditTrails'
      'JobExecutionLocks'
    ]
  }
}

// Storage Account Blob containers for file storage
module storageAccountBlobs './modules/storageaccount.containers.module.bicep' = {
  name: 'storageAccountBlobsDeploy'
  params: {
    storageAccountName: storageAccount.outputs.name
    containers: [
      {
        name: 'data-protection-keys'
        publicAccess: 'None'
      }
      {
        name: 'classes-images'
        publicAccess: 'Blob'
      }
      {
        name: 'classes-icons'
        publicAccess: 'Blob'
      }
    ]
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
    maxThroughput: 1000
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
        indexingPolicy: {
          indexingMode: 'consistent'
          automatic: true
          includedPaths: [
            { path: '/\'$type\'/?' }
            { path: '/DocumentId/?' }
            { path: '/ILvl/?' }
          ]
          excludedPaths: [
            { path: '/*' }
          ]
        }
      }
      {
        name: 'Configurations'
        partitionKey: '/Type'
        indexingPolicy: {
          indexingMode: 'consistent'
          automatic: true
          includedPaths: [
            { path: '/\'$type\'/?' }
            { path: '/Type/?' }
            { path: '/Order/?' }
          ]
          excludedPaths: [
            { path: '/*' }
          ]
        }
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
    sku: 'Free_F1'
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
        name: 'characters-tracker-reset'
      }
      {
        name: 'event-notify'
        maxDeliveryCount: 1
      }
      {
        name: 'event-command'
        maxDeliveryCount: 1
      }
      {
        name: 'event-manager'
      }
    ]
  }
}
