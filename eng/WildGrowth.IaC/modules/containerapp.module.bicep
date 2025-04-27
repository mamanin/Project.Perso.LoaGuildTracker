// =======================================================================
// Container App Module
// -----------------------------------------------------------------------
// Module: containerapp.module.bicep
// Description: Deploys an Azure Container App for the WildGrowth application
// Purpose: Runs containerized microservices for the application backend,
//          providing automatic scaling, versioning, and secure HTTPS endpoints.
//
// Author: WildGrowth Team
// Created: April 2025
// =======================================================================

import { KeyValueType } from '../types/keyvalue.type.bicep'
import { ContainerAppProbesType } from '../types/containerapp.probes.type.bicep'
import { BuildResourceName } from '../functions/core.functions.bicep'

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

@description('The user assigned identity to use for the Container App')
param managedIdentityId string

@description('The Container App Environment ID')
param containerAppEnvironmentId string

@description('The Azure Container Registry server URL')
param containerServer string

@description('The container image to deploy')
param containerImage string

@description('The number of CPU cores the container can use')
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
param cpuCore string = '0.25'

@description('The amount of memory (in Gi) allocated to the container')
param memorySize string = '0.5'

@description('Min replicas')
param minReplicas int = 0

@description('Max replicas')
param maxReplicas int = 2

@description('Environment variables for the container')
param env KeyValueType[] = []

@description('Environment variables for the container')
param probes ContainerAppProbesType[] = []

// @description('Target port for the application')
// param applicationPort int = 8081

@description('Target public port for the application')
param applicationPublicPort int = 8080

var containerAppName = BuildResourceName(prefix, 'aca', number)

resource containerApp 'Microsoft.App/containerApps@2024-03-01' = {
  name: containerAppName
  location: location
  tags: tags
  identity: {
    type: 'UserAssigned'
    userAssignedIdentities: {
      '${managedIdentityId}': {}
    }
  }
  properties: {
    managedEnvironmentId: containerAppEnvironmentId
    configuration: {
      ingress: {
        external: true
        targetPort: applicationPublicPort
        allowInsecure: false
      }
      registries: [
        {
          server: containerServer
          identity: managedIdentityId
        }
      ]
      dapr: {
        enabled: true
        appId: containerAppName
        appPort: 3501
        appProtocol: 'HTTP'
        enableApiLogging: true
        logLevel: 'debug' // TODO: Change to 'info'
      }
    }
    template: {
      containers: [
        {
          name: containerAppName
          image: '${containerServer}${containerImage}'
          resources: {
            cpu: json(cpuCore)
            memory: '${memorySize}Gi'
          }
          env: env
          probes: [for prob in probes: {
            type: prob.type
            initialDelaySeconds: 15
            periodSeconds: 30
            timeoutSeconds: 1
            httpGet: {
              port: applicationPublicPort
              path: prob.path
              scheme: 'HTTP'
            }
          }]
        }
      ]
      scale: {
        minReplicas: minReplicas
        maxReplicas: maxReplicas
      }
    }
  }
}

@description('The resource ID of the Container App')
output id string = containerApp.id

@description('The name of the Container App')
output name string = containerApp.name

@description('The FQDN of the Container App')
output fqdn string = containerApp.properties.configuration.ingress.fqdn
