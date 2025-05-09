#!/usr/bin/env pwsh
# Script to remove RBAC roles

# -----------------------------------------------------------------------
# Parameters
# -----------------------------------------------------------------------

param (
    [Parameter(Mandatory = $true)]
    [string]$ResourceGroupName,

    [Parameter(Mandatory = $true)]
    [string]$StorageAccountName,

    [Parameter(Mandatory = $true)]
    [string]$CosmosDbAccountName,

    [Parameter(Mandatory = $true)]
    [string]$ServicePrincipalId,

    [Parameter(Mandatory = $true)]
    [string]$CosmosDbRoleAssignmentId
)

# -----------------------------------------------------------------------
# Setup
# -----------------------------------------------------------------------

if (-not $servicePrincipalClientId) {
    Write-Error "Could not determine service principal client ID"
    exit 1
}

# Get the storage account
$storageAccount = Get-AzStorageAccount -ResourceGroupName $ResourceGroupName -Name $StorageAccountName

# Get the Cosmos DB account
$cosmosDbAccount = Get-AzCosmosDBAccount -ResourceGroupName $ResourceGroupName -Name $CosmosDbAccountName

# -----------------------------------------------------------------------
# Remove RBAC roles
# -----------------------------------------------------------------------

# Remove the Storage Blob Data Contributor role assignment
Remove-AzRoleAssignment -ObjectId $ServicePrincipalId -RoleDefinitionName "Storage Blob Data Contributor" -Scope $storageAccount.Id

# Remove the Cosmos DB Built-in Data Contributor role assignment
Remove-AzCosmosDBSqlRoleAssignment -AccountName $cosmosDbAccount.Name -ResourceGroupName $ResourceGroupName -Id $CosmosDbRoleAssignmentId