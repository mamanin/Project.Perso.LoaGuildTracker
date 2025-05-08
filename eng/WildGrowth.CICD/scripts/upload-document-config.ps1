#!/usr/bin/env pwsh
# Script to update JSON files with blob URLs and upload to Cosmos DB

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

# Import Azure PowerShell modules
Import-Module Az.Accounts
Import-Module Az.CosmosDB
Import-Module CosmosDB

# Add System.Web assembly for HttpUtility
Add-Type -AssemblyName System.Web

# Output parameters for debugging
Write-Output "Parameters:"
Write-Output "  Resource Group Name: $ResourceGroupName"
Write-Output "  Cosmos DB Account: $CosmosDbAccountName"
Write-Output "  Database Name: $DatabaseName"
Write-Output "  Container Name: $ContainerName"
Write-Output "  Configs Path: $ConfigsPath"

# Verify configs folder exists
if (-not (Test-Path -Path $ConfigsPath)) {
    Write-Error "Configurations folder does not exist: $ConfigsPath"
    exit 1
}

# Retrieve the image upload results from the task variable
$imageUploadResults = $null
try {
    $imageUploadResults = $ImagesBlobUploadResultsJson | ConvertFrom-Json
    Write-Output "Successfully parsed blob upload results from task variable"
}
catch {
    Write-Error "Failed to parse blob upload results from task variable: $_"
    exit 1
}
Write-Output "Found $($imageUploadResults.Count) upload results"

# Create a mapping of filenames to blob info
$imageBlobInfoMap = @{}
foreach ($result in $imageUploadResults) {
    # Get the base filename without extension
    $fileName = [System.IO.Path]::GetFileNameWithoutExtension($result.FileName)
    $imageBlobInfoMap[$fileName] = @{
        BlobUrl      = $result.BlobUrl
        IsSuccess    = $result.IsSuccess
        ErrorMessage = $result.ErrorMessage
    }
}
Write-Output "Created mapping for $($imageBlobInfoMap.Count) image blob files"

# Get all JSON files in the configs folder
$jsonFiles = Get-ChildItem -Path $ConfigsPath -Filter "*.json" -Recurse
if ($jsonFiles.Count -eq 0) {
    Write-Warning "No JSON files found in the configurations folder: $ConfigsPath"
    exit 0
}
Write-Output "Found $($jsonFiles.Count) JSON files to update"

# Retrieve the Cosmos DB information
$cosmosDbAccount = Get-AzCosmosDBAccount -ResourceGroupName $ResourceGroupName -Name $CosmosDbAccountName
if ($null -eq $cosmosDbAccount) {
    Write-Error "Failed to get Cosmos DB account context"
    exit 1
}

# Get the Azure context from the service connection
$azContext = Get-AzContext
Write-Output "Using Azure context: $($azContext.Name)"
Write-Output "Account: $($azContext.Account.Id)"
Write-Output "Tenant: $($azContext.Tenant.Id)"

# Use Azure AD token-based authentication for Cosmos DB
try {
    # Create the Cosmos DB context
    $cosmosDbContext = New-CosmosDbContext -Account $CosmosDbAccountName -Database $DatabaseName -ResourceGroupName $ResourceGroupName -MasterKeyType 'PrimaryMasterKey'
    Write-Output "Successfully created Cosmos DB context"
    
    try {
        Get-CosmosDbCollection -Context $cosmosDbContext -Id $ContainerName -ErrorAction Stop | Out-Null
        Write-Output "Verified container exists: $ContainerName"
    }
    catch {
        Write-Error "Container '$ContainerName' does not exist in database '$DatabaseName' or access issue: $_"
        throw
    }
}
catch {
    $errorMessage = "Failed to establish Cosmos DB connection: $_"
    Write-Error $errorMessage
    throw $errorMessage
}

Write-Output "Cosmos DB connection established for database: $DatabaseName, container: $ContainerName"

# -----------------------------------------------------------------------
# Update JSON files and upload to Cosmos DB
# -----------------------------------------------------------------------

$imageUpdatedCount = 0
$uploadedCount = 0
$errorCount = 0
$results = @()

foreach ($jsonFile in $jsonFiles) {
    # Read the JSON content
    Write-Output "Processing file: $($jsonFile.Name)"
    $jsonContent = Get-Content -Path $jsonFile.FullName -Raw | ConvertFrom-Json
    
    # Get and validate the document ID
    $documentId = $jsonContent.id
    if ([string]::IsNullOrEmpty($documentId)) {
        throw "Document ID is missing in $($jsonFile.Name). The JSON document must have an 'id' property."
    }
    
    # Get the base filename without extension
    $baseFileName = [System.IO.Path]::GetFileNameWithoutExtension($jsonFile.Name)
    
    # Update the ImageUrl field
    $imageUpdated = $false

    if ($imageBlobInfoMap.ContainsKey($baseFileName)) {
        $imageBlobInfo = $imageBlobInfoMap[$baseFileName]
        $imageBlobUrl = $imageBlobInfo.BlobUrl
        $imageBlobIsSuccess = $imageBlobInfo.IsSuccess
        $imageBlobError = $imageBlobInfo.ErrorMessage
        
        Write-Output "Found blob info for $baseFileName (Success: $imageBlobIsSuccess)"

        if ($imageBlobIsSuccess -eq $true -and (Get-Member -InputObject $jsonContent -Name "ImageUrl" -MemberType Properties)) {
            $jsonContent.ImageUrl = $imageBlobUrl
            $imageUpdated = $true
            Write-Output "Updated $($jsonFile.Name) with blob URL"
        }
        
        if ($imageUpdated) {
            # Save the updated JSON file
            $jsonContent | ConvertTo-Json -Depth 10 | Set-Content -Path $jsonFile.FullName
            $imageUpdatedCount++
        }
    }
    else {
        Write-Warning "No matching blob info found for $baseFileName"
        $imageBlobUrl = $null
        $imageBlobIsSuccess = $false
        $imageBlobError = "No blob information found"
    }

    try {
        # Ensure the document has a valid ID
        if ([string]::IsNullOrEmpty($documentId)) {
            throw "Document ID is missing or empty"
        }

        # Convert the document to JSON string and back to ensure it's valid JSON
        $jsonString = $jsonContent | ConvertTo-Json -Depth 10
        $cleanJsonContent = $jsonString | ConvertFrom-Json

        # Set up parameters for Cosmos DB document upload
        $cosmosParams = @{
            Context      = $cosmosDbContext
            CollectionId = $ContainerName
            DocumentBody = $cleanJsonContent
            Upsert       = $true
        }
        
        # Upload document to Cosmos DB using New-CosmosDbDocument
        Write-Output "Uploading document with ID: $documentId"
        $response = New-CosmosDbDocument @cosmosParams

        # Check if the response contains an id property to confirm success
        $isSuccess = $null -ne $response -and $null -ne $response.id -and $response.id -eq $documentId
        
        $results += [PSCustomObject]@{
            FileName           = $jsonFile.Name
            DocumentId         = $documentId
            DocumentIsSuccess  = $isSuccess
            DocumentError      = $null
            ImageBlobUrl       = $imageBlobUrl
            ImageBlobIsSuccess = $imageBlobIsSuccess
            ImageBlobError     = $imageBlobError
            IsImageUpdated     = $imageUpdated
        }
        
        Write-Output "Uploaded document to Cosmos DB with ID: $documentId"
        $uploadedCount++
    }
    catch {
        $errorMessage = $_.Exception.Message
        Write-Error "Failed to process $($jsonFile.Name): $errorMessage"
        
        # Check for specific Cosmos DB errors
        if ($errorMessage -match "400" -or $errorMessage -match "Bad Request") {
            Write-Warning "Check if the document format is valid and all required properties are present"
        } elseif ($errorMessage -match "403" -or $errorMessage -match "Forbidden") {
            Write-Warning "Check if the service principal has the right permissions on Cosmos DB"
        }
        
        $results += [PSCustomObject]@{
            FileName           = $jsonFile.Name
            DocumentId         = $documentId
            DocumentIsSuccess  = $false
            DocumentError      = $errorMessage
            ImageBlobUrl       = $imageBlobUrl
            ImageBlobIsSuccess = $imageBlobIsSuccess
            ImageBlobError     = $imageBlobError
            IsImageUpdated     = $imageUpdated
        }
        
        $errorCount++
    }
}

# -----------------------------------------------------------------------
# Output Results
# -----------------------------------------------------------------------

# Summary
Write-Output "Update and upload summary:"
Write-Output "  Total JSON files: $($jsonFiles.Count)"
Write-Output "  Updated with blob URLs: $imageUpdatedCount"
Write-Output "  Uploaded to Cosmos DB: $uploadedCount"
Write-Output "  Failed: $errorCount"

# Export results to CSV for artifact publishing
$results | Export-Csv -Path "$(Build.SourcesDirectory)/json-upload-results.csv" -NoTypeInformation
