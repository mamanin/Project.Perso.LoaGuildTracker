#!/usr/bin/env pwsh
# Script to upload configuration files to Cosmos DB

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
    [string]$ImagesBlobUploadResultsJson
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
Write-Warning "ImagesBlobUploadResultsJson: $ImagesBlobUploadResultsJson"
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
    Write-Warning "No image upload results found in the provided JSON file: $ImagesBlobUploadResultsJson"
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

    Write-Warning "imageBlobInfoMap: $imageBlobInfoMap"
    foreach ($test in $imageBlobInfoMap) {
        Write-Warning "test: $test"
        Write-Warning "test.IsSuccess: $($test.IsSuccess)"
        Write-Warning "test.BlobUrl: $($test.BlobUrl)"
        Write-Warning "test.ErrorMessage: $($test.ErrorMessage)"
    }


    if ($imageBlobInfoMap.ContainsKey($baseFileName)) {
        $imageBlobInfo = $imageBlobInfoMap[$baseFileName]
        Write-Warning "imageBlobInfo: $imageBlobInfo"
        Write-Warning "imageBlobInfo.IsSuccess: $($imageBlobInfo.IsSuccess)"
        Write-Warning "imageBlobInfo.BlobUrl: $($imageBlobInfo.BlobUrl)"
        Write-Warning "imageBlobInfo.ErrorMessage: $($imageBlobInfo.ErrorMessage)"
        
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
        }
    }
}

# -----------------------------------------------------------------------
# Output Results
# -----------------------------------------------------------------------

# Export results to CSV for artifact publishing
$results | Export-Csv -Path "deploy-classes-result.csv" -NoTypeInformation
