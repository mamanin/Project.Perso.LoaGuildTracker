#!/usr/bin/env pwsh
# Script to assign RBAC roles

# -----------------------------------------------------------------------
# Parameters
# -----------------------------------------------------------------------

param (
    [Parameter(Mandatory = $true)]
    [string]$ResourceGroupName,

    [Parameter(Mandatory = $true)]
    [string]$StorageAccountName,

    [Parameter(Mandatory = $true)]
    [string]$CosmosDbAccountName
)

# -----------------------------------------------------------------------
# Setup
# -----------------------------------------------------------------------

# Get the current service principal ID and lookup Object ID
$servicePrincipalClientId = (Get-AzContext).Account.Id
if (-not $servicePrincipalClientId) {
    Write-Error "Could not determine service principal client ID"
    exit 1
}

# Get the service principal's object ID using the client ID
$servicePrincipal = Get-AzADServicePrincipal -ApplicationId $servicePrincipalClientId
if (-not $servicePrincipal.Id) {
    Write-Error "Could not determine service principal object ID"
    exit 1
}

# -----------------------------------------------------------------------
# Assign RBAC roles
# -----------------------------------------------------------------------

# Assign Storage Blob Data Contributor role
$storageAccount = Get-AzStorageAccount -ResourceGroupName $ResourceGroupName -Name $StorageAccountName
New-AzRoleAssignment -ObjectId $servicePrincipal.Id -RoleDefinitionName "Storage Blob Data Contributor" -Scope $storageAccount.Id

# Assign Cosmos DB Built-in Data Contributor role
$cosmosDbAccount = Get-AzCosmosDBAccount -ResourceGroupName $ResourceGroupName -Name $CosmosDbAccountName
$roleDefinitionId = "00000000-0000-0000-0000-000000000002"
$cosmosRoleAssignment = New-AzCosmosDBSqlRoleAssignment -AccountName $cosmosDbAccount.Name -ResourceGroupName $ResourceGroupName -RoleDefinitionId $roleDefinitionId -PrincipalId $servicePrincipal.Id -Scope "/"

# -----------------------------------------------------------------------
# Output Results
# -----------------------------------------------------------------------

Write-Output "Service Principal ID: $($servicePrincipal.Id)"
Write-Output "Cosmos DB Role Assignment ID: $($cosmosRoleAssignment.Id)"

Write-Output "##vso[task.setvariable variable=ServicePrincipalId;isOutput=true]$($servicePrincipal.Id)"
Write-Output "##vso[task.setvariable variable=CosmosDbRoleAssignmentId;isOutput=true]$($cosmosRoleAssignment.Id)"