// filepath: c:\Projects\Perso\LostArkGuild\eng\WildGrowth.IaaC\infra\modules\appinsights.bicep
// =======================================================================
// appinsights.module.bicep
// -----------------------------------------------------------------------
// Deploys Application Insights for the WildGrowth application
// This resource provides application performance monitoring, usage analytics,
// and error tracking for the web application and API services.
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

@description('The location of the Application Insights resource')
param location string = resourceGroup().location

@description('Resource tags')
param tags object = {}

@description('The ID of the Log Analytics workspace to which the data will be ingested')
param logAnalyticsWorkspaceId string

// Define variable for resource name with trigram
var appInsightsName = '${prefix}ain${number}'

resource appInsights 'Microsoft.Insights/components@2020-02-02' = {
  name: appInsightsName
  location: location
  tags: tags
  kind: 'web'
  properties: {
    Application_Type: 'web'
    WorkspaceResourceId: logAnalyticsWorkspaceId
    IngestionMode: 'LogAnalytics'
  }
}

@description('The instrumentation key of the Application Insights resource')
output instrumentationKey string = appInsights.properties.InstrumentationKey

@description('The connection string of the Application Insights resource')
output connectionString string = appInsights.properties.ConnectionString

@description('The name of the Application Insights resource')
output name string = appInsights.name

@description('The ID of the Application Insights resource')
output id string = appInsights.id
