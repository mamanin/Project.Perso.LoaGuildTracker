#!/usr/bin/env pwsh
# Script to upload classes configuration files to Cosmos DB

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
    [string]$ConfigsPath,
    
    [Parameter(Mandatory = $true)]
    [string]$ImagesBlobUploadResultsJson,
    
    [Parameter(Mandatory = $true)]
    [string]$IconsBlobUploadResultsJson    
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

# Retrieve the image upload results from the task variable
$imageBlobInfoMap = @{}
$imagesResult = $ImagesBlobUploadResultsJson | ConvertFrom-Json
foreach ($result in $imagesResult) {
    $fileName = [System.IO.Path]::GetFileNameWithoutExtension($result.FileName)
    $imageBlobInfoMap[$fileName] = @{
        BlobUrl      = $result.BlobUrl
        IsSuccess    = $result.IsSuccess
        ErrorMessage = $result.ErrorMessage
    }
}
if ($imageBlobInfoMap.Count -eq 0) {
    Write-Warning "No image upload results found in the provided JSON file."
}

# Retrieve the icons upload results from the task variable
$iconBlobInfoMap = @{}
$iconsResult = $IconsBlobUploadResultsJson | ConvertFrom-Json
foreach ($result in $iconsResult) {
    $fileName = [System.IO.Path]::GetFileNameWithoutExtension($result.FileName)
    $iconBlobInfoMap[$fileName] = @{
        BlobUrl      = $result.BlobUrl
        IsSuccess    = $result.IsSuccess
        ErrorMessage = $result.ErrorMessage
    }
}
if ($iconBlobInfoMap.Count -eq 0) {
    Write-Warning "No icon upload results found in the provided JSON file."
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
    
    # Replace the URL in the JSON content if it exists
    $updated = $false

    if ($imageBlobInfoMap.ContainsKey($baseFileName)) {
        $imageBlobInfo = $imageBlobInfoMap[$baseFileName]
        
        if ($imageBlobInfo.IsSuccess -eq $true -and (Get-Member -InputObject $jsonContent -Name "ImageUrl" -MemberType Properties)) {
            $jsonContent.ImageUrl = $imageBlobInfo.BlobUrl
            $updated = $true
        }
    }
    else {
        $imageBlobInfo = @{
            BlobUrl      = $null
            IsSuccess    = $false
            ErrorMessage = "No blob information found for $baseFileName"
        }
    }

    if ($iconBlobInfoMap.ContainsKey($baseFileName)) {
        $iconBlobInfo = $iconBlobInfoMap[$baseFileName]

        if ($iconBlobInfo.IsSuccess -eq $true -and (Get-Member -InputObject $jsonContent -Name "IconUrl" -MemberType Properties)) {
            $jsonContent.IconUrl = $iconBlobInfo.BlobUrl
            $updated = $true
        }
    }
    else {
        $iconBlobInfo = @{
            BlobUrl      = $null
            IsSuccess    = $false
            ErrorMessage = "No blob information found for $baseFileName"
        }
    }
    
    # Save the updated JSON content back to the file if it was updated
    if ($updated) {
        $jsonContent | ConvertTo-Json -Depth 10 | Set-Content -Path $jsonFile.FullName
    }

    # Upload the JSON content to Cosmos DB
    try {
        if ([string]::IsNullOrEmpty($jsonContent.id) -or [string]::IsNullOrEmpty($jsonContent.Type)) {
            throw "Document ID or Type are missing or empty"
        }
        
        $jsonString = $jsonContent | ConvertTo-Json -Depth 10 -Compress

        $response = New-CosmosDbDocument -Context $cosmosDbContext -CollectionId $ContainerName -DocumentBody $jsonString -PartitionKey $jsonContent.Type -Upsert $true

        $isSuccess = $null -ne $response -and $null -ne $response.id -and $response.id -eq $jsonContent.id
        $results += [PSCustomObject]@{
            FileName              = $baseFileName
            DocumentId            = $jsonContent.id
            DocumentIsSuccess     = $isSuccess
            DocumentError         = $null
            IsReplaceSuccess      = $updated
            ImageBlobUrl          = $imageBlobInfo.BlobUrl
            IsImageReplaceSuccess = $imageBlobInfo.IsSuccess
            ImageReplaceError     = $imageBlobInfo.ErrorMessage
            IconBlobUrl           = $iconBlobInfo.BlobUrl
            IsIconReplaceSuccess  = $iconBlobInfo.IsSuccess
            IconReplaceError      = $iconBlobInfo.ErrorMessage
        }
    }
    catch {
        $results += [PSCustomObject]@{
            FileName              = $baseFileName
            DocumentId            = $jsonContent.id
            DocumentIsSuccess     = $false
            DocumentError         = $_.Exception.Message
            IsReplaceSuccess      = $updated
            ImageBlobUrl          = $imageBlobInfo.BlobUrl
            IsImageReplaceSuccess = $imageBlobInfo.IsSuccess
            ImageReplaceError     = $imageBlobInfo.ErrorMessage
            IconBlobUrl           = $iconBlobInfo.BlobUrl
            IsIconReplaceSuccess  = $iconBlobInfo.IsSuccess
            IconReplaceError      = $iconBlobInfo.ErrorMessage
        }
    }
}

# -----------------------------------------------------------------------
# Output Results
# -----------------------------------------------------------------------

# Export results to CSV for artifact publishing
$results | Export-Csv -Path "deploy-classes-result.csv" -NoTypeInformation
