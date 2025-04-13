// =======================================================================
// main.module.bicep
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
@description('Prefix stands for Lost Ark Wild Growth')
var prefix = 'loawdg'

@description('Tags for all resources')
var tags = {
  application: prefix
  'managed-by': 'bicep'
}

module logAnalytics './modules/loganalytics.module.bicep' = {
  name: 'logAnalyticsDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
  }
}

module appInsights './modules/appinsights.module.bicep' = {
  name: 'appInsightsDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
    logAnalyticsWorkspaceId: logAnalytics.outputs.id
  }
}

module keyVault './modules/keyvault.module.bicep' = {
  name: 'keyVaultDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
  }
}

module storageAccount './modules/storage.module.bicep' = {
  name: 'storageAccountDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
    skuName: 'Standard_LRS'
  }
}

module storageTables './modules/storage.tables.module.bicep' = {
  name: 'storageTablesDeploy'
  params: {
    storageAccountName: storageAccount.outputs.name
    tableNames: [
      'UserAccessRoles'
      'GuildCharacterRegistrations'
      'UserCharacterRegistrations'
      'UserGuildRegistrations'
      'GuildSharedCode'
    ]
  }
}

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

module containerRegistry './modules/containerregistry.module.bicep' = {
  name: 'containerRegistryDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
    sku: 'Basic'
  }
}

module cosmosDb './modules/cosmos.module.bicep' = {
  name: 'cosmosDbDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
  }
}

module cosmosDatabase './modules/cosmos.database.module.bicep' = {
  name: 'cosmosDatabaseDeploy'
  params: {
    cosmosDbAccountName: cosmosDb.outputs.name
    databaseName: 'WildGrowth'
    tags: tags
  }
}

module cosmosContainers './modules/cosmos.containers.module.bicep' = {
  name: 'cosmosContainersDeploy'
  params: {
    cosmosDbAccountName: cosmosDb.outputs.name
    databaseName: cosmosDatabase.outputs.name
    containers: [
      {
        name: 'AppData'
        partitionKeyPath: '/DocumentId'
        throughput: 1000
      }
      {
        name: 'Configurations'
        partitionKeyPath: '/Type'
        throughput: 1000
      }
    ]
    tags: tags
  }
}

module webPubSub './modules/webpubsub.module.bicep' = {
  name: 'webPubSubDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
  }
}

module containerAppEnvironment './modules/containerappenv.module.bicep' = {
  name: 'containerAppEnvironmentDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
    logAnalyticsWorkspaceId: logAnalytics.outputs.customerId
  }
}

module containerApp './modules/containerapp.module.bicep' = {
  name: 'containerAppDeploy'
  params: {
    prefix: prefix
    number: '001'
    location: location
    tags: tags
    containerAppEnvironmentId: containerAppEnvironment.outputs.id
    containerImage: '${containerRegistry.outputs.loginServer}/wildgrowth/api:latest'
    enableSystemIdentity: true
    environmentVariables: [] // TODO
  }
}

// // Define role definition IDs
// var roles = {
//   storageBlobDataContributor: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'ba92f5b4-2d11-453d-a403-e96b0029c9fe')
//   cosmosDbDataContributor: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '00000000-0000-0000-0000-000000000002')
//   keyVaultSecretsUser: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '4633458b-17de-408a-b874-0445c86b69e6')
//   webPubSubServer: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'a7dd0454-cbdd-472d-b526-55c957b0a285')
//   acrPull: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '7f951dda-4ed3-4680-a7ca-43fe172d538d')
//   logAnalyticsContributor: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '92aaf0da-9dab-42b6-94a3-d43ce8d16293')
// }

// // Assign Storage Blob Data Contributor role to Container App for Storage Account access
// module storageRoleAssignment './modules/roleassignment.module.bicep' = {
//   name: 'storageRoleAssignment'
//   params: {
//     principalId: containerApp.outputs.principalId
//     principalType: 'ServicePrincipal'
//     roleDefinitionId: roles.storageBlobDataContributor
//     desc: 'Allows Container App to access Storage Account data'
//     nameSuffix: 'storage-blob-data-contributor'
//   }
// }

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
