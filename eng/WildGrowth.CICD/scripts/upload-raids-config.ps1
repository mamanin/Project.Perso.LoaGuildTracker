#!/usr/bin/env pwsh
# Script to upload raids configuration files to Cosmos DB

# -----------------------------------------------------------------------
# Parameters
# -----------------------------------------------------------------------

param (
    [Parameter(Mandatory = $true)]
    [string]$ResourceGroupName,

    [Parameter(Mandatory = $true)]
    [string]$CosmosDbAccountName,

    [Parameter(Mandatory = $true)]
    [string]$DatabaseName,

    [Parameter(Mandatory = $true)]
    [string]$ContainerName,

    [Parameter(Mandatory = $true)]
    [string]$ConfigsPath
)

# -----------------------------------------------------------------------
# Setup
# -----------------------------------------------------------------------

Import-Module Az.Accounts
Import-Module Az.CosmosDB
Import-Module CosmosDB

if (-not (Test-Path -Path $ConfigsPath)) {
    Write-Error "Configurations folder does not exist: $ConfigsPath"
    exit 1
}

# Set up the Cosmos DB context
try {
    $cosmosDbContext = New-CosmosDbContext -Account $CosmosDbAccountName -Database $DatabaseName -ResourceGroupName $ResourceGroupName -MasterKeyType 'PrimaryMasterKey'
    if ($null -eq $cosmosDbContext) {
        throw "Failed to create Cosmos DB context"
    }
}
catch {
    throw "Failed to establish Cosmos DB connection: $_"
}

# Get all JSON files in the configs folder
$jsonFiles = Get-ChildItem -Path $ConfigsPath -Filter "*.json" -Recurse
if ($jsonFiles.Count -eq 0) {
    Write-Warning "No JSON files found in the configurations folder: $ConfigsPath"
    exit 0
}

# -----------------------------------------------------------------------
# Update JSON files and upload to Cosmos DB
# -----------------------------------------------------------------------

$results = @()

foreach ($jsonFile in $jsonFiles) {
    $jsonContent = Get-Content -Path $jsonFile.FullName -Raw | ConvertFrom-Json
    $baseFileName = [System.IO.Path]::GetFileNameWithoutExtension($jsonFile.Name)
    
    # Upload the JSON content to Cosmos DB
    try {
        if ([string]::IsNullOrEmpty($jsonContent.id) -or [string]::IsNullOrEmpty($jsonContent.Type)) {
            throw "Document ID or Type are missing or empty"
        }
        
        $jsonString = $jsonContent | ConvertTo-Json -Depth 10 -Compress

        $response = New-CosmosDbDocument -Context $cosmosDbContext -CollectionId $ContainerName -DocumentBody $jsonString -PartitionKey $jsonContent.Type -Upsert $true

        $isSuccess = $null -ne $response -and $null -ne $response.id -and $response.id -eq $jsonContent.id
        $results += [PSCustomObject]@{
            FileName          = $baseFileName
            DocumentId        = $jsonContent.id
            DocumentIsSuccess = $isSuccess
            DocumentError     = $null
        }
    }
    catch {
        $results += [PSCustomObject]@{
            FileName          = $baseFileName
            DocumentId        = $jsonContent.id
            DocumentIsSuccess = $false
            DocumentError     = $_.Exception.Message
        }
    }
}

# -----------------------------------------------------------------------
# Output Results
# -----------------------------------------------------------------------

# Export results to CSV for artifact publishing
$results | Export-Csv -Path "deploy-raids-result.csv" -NoTypeInformation