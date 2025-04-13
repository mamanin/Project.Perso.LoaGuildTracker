// filepath: c:\Projects\Perso\LostArkGuild\eng\WildGrowth.IaaC\infra\modules\containerapp.bicep
// =======================================================================
// containerapp.module.bicep
// -----------------------------------------------------------------------
// Deploys an Azure Container App for the WildGrowth application
// This resource runs containerized microservices for the application backend,
// providing automatic scaling, versioning, and secure HTTPS endpoints.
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

@description('The location of the Container App')
param location string = resourceGroup().location

@description('Resource tags')
param tags object = {}

@description('The Container App Environment ID')
param containerAppEnvironmentId string

@description('The container image to deploy')
param containerImage string = 'mcr.microsoft.com/dotnet/aspnet:9.0'

@description('The number of CPU cores the container can use.')
@allowed([
  '0.25'
  '0.5'
  '0.75'
  '1.0'
  '1.25'
  '1.5'
  '1.75'
  '2.0'
])
param cpuCore string = '0.5'

@description('The amount of memory (in GB) allocated to the container')
param memorySize string = '1.0'

@description('Min replicas')
param minReplicas int = 0

@description('Max replicas')
param maxReplicas int = 2

@description('Application port')
param applicationPort int = 80

@description('Environment variables for the container')
param environmentVariables array = []

@description('Whether to enable system-assigned identity')
param enableSystemIdentity bool = false

@description('Target port for ingress traffic')
param targetPort int = 80

// Define variable for resource name with trigram
var containerAppName = '${prefix}cap${number}'

resource containerApp 'Microsoft.App/containerApps@2024-03-01' = {
  name: containerAppName
  location: location
  tags: tags
  identity: enableSystemIdentity ? {
    type: 'SystemAssigned'
  } : null
  properties: {
    managedEnvironmentId: containerAppEnvironmentId
    configuration: {
      ingress: {
        external: true
        targetPort: targetPort
        allowInsecure: false
        traffic: [
          {
            latestRevision: true
            weight: 100
          }
        ]
        transport: 'auto'
      }
      registries: []
      secrets: []
    }
    template: {
      containers: [
        {
          name: containerAppName
          image: containerImage
          resources: {
            cpu: json(cpuCore)
            memory: '${memorySize}Gi'
          }
          env: environmentVariables
          probes: [
            {
              type: 'Liveness'
              httpGet: {
                path: '/health'
                port: applicationPort
                scheme: 'HTTP'
              }
              initialDelaySeconds: 10
              periodSeconds: 30
              failureThreshold: 3
              successThreshold: 1
              timeoutSeconds: 1
            }
          ]
        }
      ]
      scale: {
        minReplicas: minReplicas
        maxReplicas: maxReplicas
        rules: [
          {
            name: 'http-rule'
            http: {
              metadata: {
                concurrentRequests: '100'
              }
            }
          }
        ]
      }
    }
  }
}

@description('The FQDN of the Container App')
output fqdn string = containerApp.properties.configuration.ingress.fqdn

@description('The name of the Container App')
output name string = containerApp.name

@description('The resource ID of the Container App')
output id string = containerApp.id

@description('The principal ID of the Container App system-assigned managed identity')
output principalId string = enableSystemIdentity ? containerApp.identity.principalId : ''
