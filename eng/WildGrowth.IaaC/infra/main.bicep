// =======================================================================
// main.bicep
// -----------------------------------------------------------------------
// Main Infrastructure as Code (IaC) template for the WildGrowth application
// This template deploys all Azure resources needed for the WildGrowth
// Lost Ark guild management application.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

@description('The Azure region for deploying resources')
param location string = resourceGroup().location

// Variables for naming convention
// 'loawdg' prefix stands for Lost Ark Wild Growth
var prefix = 'loawdg'

@description('Tags for all resources')
param tags object = {
  application: 'loawdg'
  iacTool: 'bicep'
}

// =======================================================================
// Monitoring Resources
// -----------------------------------------------------------------------
// These resources enable application monitoring, logging, and diagnostics

// Deploy Log Analytics Workspace for centralized logging
// This workspace collects logs from all application components
module logAnalytics './modules/loganalytics.bicep' = {
  name: 'logAnalyticsDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
  }
}

// Deploy Application Insights for application performance monitoring
// Linked to the Log Analytics workspace for consolidated monitoring
module appInsights './modules/appinsights.bicep' = {
  name: 'appInsightsDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
    logAnalyticsWorkspaceId: logAnalytics.outputs.id
  }
}

// =======================================================================
// Security & Storage Resources
// -----------------------------------------------------------------------
// These resources provide secure storage for secrets and general data

// Deploy Key Vault for storing and managing application secrets
// Used to securely store connection strings, API keys, and certificates
module keyVault './modules/keyvault.bicep' = {
  name: 'keyVaultDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
  }
}

// Deploy Storage Account for general storage needs
// Used for storing blobs, files, queues and tables required by the application
module storageAccount './modules/storageaccount.bicep' = {
  name: 'storageAccountDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
  }
}

// Deploy Container Registry for storing and managing container images
// Used to build, store, and manage Docker container images for the application
module containerRegistry './modules/containerregistry.bicep' = {
  name: 'containerRegistryDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
    sku: 'Standard'  // Using Standard tier for better performance and storage
    adminUserEnabled: true
  }
}

// =======================================================================
// Database & Messaging Resources
// -----------------------------------------------------------------------
// These resources provide data storage and real-time communication capabilities

// Deploy Cosmos DB for NoSQL database
// Provides a globally distributed, multi-model database service
// Used to store guild data, player information, and activity logs
module cosmosDb './modules/cosmosdb.bicep' = {
  name: 'cosmosDbDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
  }
}

// Deploy Web PubSub for real-time messaging
// Enables real-time web communication between server and clients
// Used for guild chat, event notifications, and activity updates
module webPubSub './modules/webpubsub.bicep' = {
  name: 'webPubSubDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
  }
}

// =======================================================================
// Application Hosting Resources
// -----------------------------------------------------------------------
// These resources provide containerized hosting for the application

// Deploy Container App Environment for hosting the API
// Creates a managed Kubernetes-based environment for running containerized applications
// Provides networking, scaling, and security features for container apps
module containerAppEnvironment './modules/containerappenv.bicep' = {
  name: 'containerAppEnvironmentDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
    logAnalyticsWorkspaceId: logAnalytics.outputs.customerId
  }
}

// Deploy Container App for the API
// Hosts the WildGrowth API in a containerized environment
// Provides HTTP endpoint for client applications and manages scaling
module containerApp './modules/containerapp.bicep' = {
  name: 'containerAppDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
    containerAppEnvironmentId: containerAppEnvironment.outputs.id
    containerImage: '${containerRegistry.outputs.loginServer}/wildgrowth/api:latest' // Using image from our ACR
    enableSystemIdentity: true
    environmentVariables: [
      {
        name: 'ASPNETCORE_ENVIRONMENT'
        value: 'Development'
      }
      {
        name: 'APPINSIGHTS_INSTRUMENTATIONKEY'
        value: appInsights.outputs.instrumentationKey
      }
      {
        name: 'StorageAccount__Name'
        value: storageAccount.outputs.name
      }
      {
        name: 'StorageAccount__Endpoint'
        value: storageAccount.outputs.blobEndpoint
      }
      {
        name: 'CosmosDb__AccountName'
        value: cosmosDb.outputs.name
      }
      {
        name: 'CosmosDb__EndpointUri'
        value: cosmosDb.outputs.documentEndpoint
      }
      {
        name: 'WebPubSub__Name'
        value: webPubSub.outputs.name
      }
      {
        name: 'KeyVault__Name'
        value: keyVault.outputs.name
      }
      {
        name: 'KeyVault__Uri'
        value: keyVault.outputs.vaultUri
      }
      {
        name: 'ContainerRegistry__LoginServer'
        value: containerRegistry.outputs.loginServer
      }
    ]
  }
}

// =======================================================================
// RBAC Role Assignments
// -----------------------------------------------------------------------
// These resource assignments grant the Container App's managed identity
// access to other Azure resources using RBAC instead of connection strings

// Define role definition IDs
var roles = {
  storageBlobDataContributor: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'ba92f5b4-2d11-453d-a403-e96b0029c9fe')
  cosmosDbDataContributor: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '00000000-0000-0000-0000-000000000002')
  keyVaultSecretsUser: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '4633458b-17de-408a-b874-0445c86b69e6')
  webPubSubServer: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'a7dd0454-cbdd-472d-b526-55c957b0a285')
  acrPull: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '7f951dda-4ed3-4680-a7ca-43fe172d538d')
  logAnalyticsContributor: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '92aaf0da-9dab-42b6-94a3-d43ce8d16293')
}

// Assign Storage Blob Data Contributor role to Container App for Storage Account access
module storageRoleAssignment './modules/roleassignment.bicep' = {
  name: 'storageRoleAssignment'
  params: {
    principalId: containerApp.outputs.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: roles.storageBlobDataContributor
    desc: 'Allows Container App to access Storage Account data'
    nameSuffix: 'storage-blob-data-contributor'
  }
}

// Assign CosmosDB Data Contributor role to Container App for Cosmos DB access
module cosmosDbRoleAssignment './modules/roleassignment.bicep' = {
  name: 'cosmosDbRoleAssignment'
  params: {
    principalId: containerApp.outputs.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: roles.cosmosDbDataContributor
    desc: 'Allows Container App to access CosmosDB data'
    nameSuffix: 'documentdb-data-contributor'
  }
}

// Assign Key Vault Secrets User role to Container App for Key Vault access
module keyVaultRoleAssignment './modules/roleassignment.bicep' = {
  name: 'keyVaultRoleAssignment'
  params: {
    principalId: containerApp.outputs.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: roles.keyVaultSecretsUser
    desc: 'Allows Container App to access Key Vault secrets'
    nameSuffix: 'key-vault-secrets-user'
  }
}

// Assign Web PubSub Reader and Publisher roles to Container App
module webPubSubRoleAssignment './modules/roleassignment.bicep' = {
  name: 'webPubSubRoleAssignment'
  params: {
    principalId: containerApp.outputs.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: roles.webPubSubServer
    desc: 'Allows Container App to publish and receive Web PubSub messages'
    nameSuffix: 'webpubsub-server'
  }
}

// Assign ACR Pull role to Container App for Container Registry access
module acrRoleAssignment './modules/roleassignment.bicep' = {
  name: 'acrRoleAssignment'
  params: {
    principalId: containerApp.outputs.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: roles.acrPull
    desc: 'Allows Container App to pull images from Container Registry'
    nameSuffix: 'acr-pull'
  }
}

// Define outputs that can be used by other processes or for information
@description('The Container App name')
output containerAppName string = containerApp.outputs.name

@description('The Container App FQDN')
output containerAppFqdn string = containerApp.outputs.fqdn

@description('The CosmosDB endpoint')
output cosmosDbEndpoint string = cosmosDb.outputs.documentEndpoint

@description('The name of the deployed Key Vault')
output keyVaultName string = keyVault.outputs.name

@description('The Web PubSub endpoint')
output webPubSubEndpoint string = webPubSub.outputs.endpoint

@description('The Application Insights instrumentation key')
output appInsightsInstrumentationKey string = appInsights.outputs.instrumentationKey

@description('The Container Registry login server')
output containerRegistryLoginServer string = containerRegistry.outputs.loginServer

@description('The Container Registry name')
output containerRegistryName string = containerRegistry.outputs.name

@description('The resource group where all resources are deployed')
output resourceGroupName string = resourceGroup().name
