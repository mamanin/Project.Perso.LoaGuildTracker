// filepath: c:\Projects\Perso\LostArkGuild\eng\WildGrowth.IaaC\infra\modules\loganalytics.bicep
// =======================================================================
// loganalytics.bicep
// -----------------------------------------------------------------------
// Deploys a Log Analytics workspace for the WildGrowth application
// This resource enables centralized logging and monitoring for all
// application components, collecting logs, metrics, and telemetry data.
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

@description('The location of the Log Analytics workspace')
param location string = resourceGroup().location

@description('Resource tags')
param tags object = {}

@description('The sku of the Log Analytics workspace')
param sku string = 'PerGB2018'

@description('The number of days to retain logs')
param retentionInDays int = 30

// Define variable for resource name with trigram
var logAnalyticsName = '${prefix}log${number}'

resource logAnalytics 'Microsoft.OperationalInsights/workspaces@2022-10-01' = {
  name: logAnalyticsName
  location: location
  tags: tags
  properties: {
    sku: {
      name: sku
    }
    retentionInDays: retentionInDays
    features: {
      enableLogAccessUsingOnlyResourcePermissions: true
    }
    workspaceCapping: {
      dailyQuotaGb: -1
    }
    publicNetworkAccessForIngestion: 'Enabled'
    publicNetworkAccessForQuery: 'Enabled'
  }
}

@description('The ID of the Log Analytics workspace')
output id string = logAnalytics.id

@description('The name of the Log Analytics workspace')
output name string = logAnalytics.name

@description('The Customer ID of the Log Analytics workspace')
output customerId string = logAnalytics.properties.customerId

@description('The primary shared key of the Log Analytics workspace')
output sharedKey string = logAnalytics.listKeys().primarySharedKey
