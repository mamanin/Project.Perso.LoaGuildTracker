// filepath: c:\Projects\Perso\LostArkGuild\eng\WildGrowth.IaaC\infra\modules\containerappenv.bicep
// =======================================================================
// containerappenv.module.bicep
// -----------------------------------------------------------------------
// Deploys an Azure Container App Environment for the WildGrowth application
// This resource provides a fully managed environment for running containerized
// applications with built-in orchestration, scaling, and networking features.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

@description('The naming prefix for resource naming')
@minLength(4)
param prefix string

@description('The number for resource naming')
@minLength(3)
param number string = '001'

@description('The location of the Container App Environment')
param location string = resourceGroup().location

@description('Resource tags')
param tags object = {}

@description('Log Analytics workspace ID')
param logAnalyticsWorkspaceId string

// Define variable for resource name with trigram
var containerAppEnvironmentName = '${prefix}cae${number}'

resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2024-03-01' = {
  name: containerAppEnvironmentName
  location: location
  tags: tags
  properties: {
    appLogsConfiguration: {
      destination: 'log-analytics'
      logAnalyticsConfiguration: {
        customerId: logAnalyticsWorkspaceId
      }
    }
    zoneRedundant: false
    workloadProfiles: [
      {
        name: 'Consumption'
        workloadProfileType: 'Consumption'
      }
    ]
  }
}

@description('The ID of the Container App Environment')
output id string = containerAppEnvironment.id

@description('The name of the Container App Environment')
output name string = containerAppEnvironment.name
