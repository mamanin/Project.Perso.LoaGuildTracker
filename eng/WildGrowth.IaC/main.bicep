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

@description('The name of the resource group to deploy to.')
var location = resourceGroup().location

@description('The name prefix of the resource to deploy.')
var prefix = 'loawdg'

@description('The tags to apply to all resources.')
var tags ={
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

// -----------------------------------------------------------------------
// Storage Resources
// -----------------------------------------------------------------------

// Storage Account for blob storage and table storage
module storageAccount './modules/storage.module.bicep' = {
  name: 'storageAccountDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
    skuName: 'Standard_LRS'
    blobPublicAccess: true
  }
}

// Storage Tables for structured data storage
module storageTables './modules/storage.tables.module.bicep' = {
  name: 'storageTablesDeploy'
  params: {
    storageAccountName: storageAccount.outputs.name
    tableNames: [
      'UserAccessRoles'
      'GuildCharacterRegistrations'
      'UserCharacterRegistrations'
      'UserGuildRegistrations'
      'GuildSharedCodes'
    ]
  }
}

// Storage Blob containers for file storage
module storageBlobs './modules/storage.blobs.module.bicep' = {
  name: 'storageBlobsDeploy'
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
// Container App Resources
// -----------------------------------------------------------------------

// Creates a managed environment for hosting container apps
// This environment is connected to the Log Analytics workspace for monitoring
module containerAppEnvironment './modules/containerappenv.module.bicep' = {
  name: 'containerAppEnvironmentDeploy'
  params: {
    prefix: prefix
    location: location
    tags: tags
    logAnalyticsWorkspaceId: logAnalytics.outputs.customerId
  }
}

// Deploys the API application identity for the container app
module apiIdentity './modules/identity.userassigned.module.bicep' = {
  name: 'apiIdentityDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: union(tags, { application: 'api' })
  }
}

// Deploys the api application container to the environment
// Uses the container image from the Azure Container Registry
module containerAppBackend './modules/containerapp.module.bicep' = {
  name: 'containerAppBackendDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: union(tags, { application: 'api' })
    managedIdentityId: apiIdentity.outputs.id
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

// Deploys the API application identity for the container app
module clientIdentity './modules/identity.userassigned.module.bicep' = {
  name: 'clientIdentityDeploy'
  params: {
    prefix: prefix
    number: '002'
    location: location
    tags: union(tags, { application: 'client' })
  }
}

// Deploys the client application container to the environment
// Uses the container image from the Azure Container Registry
module containerAppFrontend './modules/containerapp.module.bicep' = {
  name: 'containerAppFrontendDeploy'
  params: {
    prefix: prefix
    number: '002'
    location: location
    tags: union(tags, { application: 'client' })
    managedIdentityId: clientIdentity.outputs.id
    containerAppEnvironmentId: containerAppEnvironment.outputs.id
    containerServer: containerRegistry.outputs.loginServer
    containerImage: '/wildgrowth/client:latest'
    env: [] // TODO
  }
}

// -----------------------------------------------------------------------
// Role Assignments
// -----------------------------------------------------------------------

// Define role definition IDs
var roles = {
  storageBlobDataContributor: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'ba92f5b4-2d11-453d-a403-e96b0029c9fe')
  storageTableDataContributor: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '0a9a7e1f-b9d0-4cc4-a60d-0319b160aaa3')
  cosmosDbDataContributor: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '00000000-0000-0000-0000-000000000002')
  keyVaultSecretsUser: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '4633458b-17de-408a-b874-0445c86b69e6')
  webPubSubServer: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'a7dd0454-cbdd-472d-b526-55c957b0a285')
  acrPull: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '7f951dda-4ed3-4680-a7ca-43fe172d538d')
  logAnalyticsContributor: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '92aaf0da-9dab-42b6-94a3-d43ce8d16293')
}

// Assign Storage Blob Data Contributor role to Container App for Storage Account access
module storageRoleAssignment './modules/roleassignment.module.bicep' = {
  name: 'storageRoleAssignment'
  params: {
    scopeId: storageAccount.outputs.id
    principalId: apiIdentity.outputs.principalId
    roleDefinitionId: roles.storageBlobDataContributor
    desc: 'Allows Container App to access Storage Account blob data'
  }
}

// Assign Storage Table Data Contributor role to Container App for Storage Account access
module storageTableRoleAssignment './modules/roleassignment.module.bicep' = {
  name: 'storageTableRoleAssignment'
  params: {
    scopeId: storageAccount.outputs.id
    principalId: apiIdentity.outputs.principalId
    roleDefinitionId: roles.storageTableDataContributor
    desc: 'Allows Container App to access Storage Account table data'
  }
}

// // Assign CosmosDB Data Contributor role to Container App for Cosmos DB access
// module cosmosDbRoleAssignment './modules/roleassignment.module.bicep' = {
//   name: 'cosmosDbRoleAssignment'
//   params: {
//     principalId: containerApp.outputs.principalId
//     principalType: 'ServicePrincipal'
//     roleDefinitionId: roles.cosmosDbDataContributor
//     desc: 'Allows Container App to access CosmosDB data'
//     nameSuffix: 'documentdb-data-contributor'
//   }
// }
//
// // Assign Key Vault Secrets User role to Container App for Key Vault access
// module keyVaultRoleAssignment './modules/roleassignment.module.bicep' = {
//   name: 'keyVaultRoleAssignment'
//   params: {
//     principalId: containerApp.outputs.principalId
//     principalType: 'ServicePrincipal'
//     roleDefinitionId: roles.keyVaultSecretsUser
//     desc: 'Allows Container App to access Key Vault secrets'
//     nameSuffix: 'key-vault-secrets-user'
//   }
// }
//
// // Assign Web PubSub Reader and Publisher roles to Container App
// module webPubSubRoleAssignment './modules/roleassignment.module.bicep' = {
//   name: 'webPubSubRoleAssignment'
//   params: {
//     principalId: containerApp.outputs.principalId
//     principalType: 'ServicePrincipal'
//     roleDefinitionId: roles.webPubSubServer
//     desc: 'Allows Container App to publish and receive Web PubSub messages'
//     nameSuffix: 'webpubsub-server'
//   }
// }
//
// // Assign ACR Pull role to Container App for Container Registry access
// module acrRoleAssignment './modules/roleassignment.module.bicep' = {
//   name: 'acrRoleAssignment'
//   params: {
//     principalId: containerApp.outputs.principalId
//     principalType: 'ServicePrincipal'
//     roleDefinitionId: roles.acrPull
//     desc: 'Allows Container App to pull images from Container Registry'
//     nameSuffix: 'acr-pull'
//   }
// }
