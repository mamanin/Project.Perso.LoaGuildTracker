#!/usr/bin/env pwsh
# Script to update JSON files with blob URLs and upload to Cosmos DB

# -----------------------------------------------------------------------
# Parameters
# -----------------------------------------------------------------------

param (
    [Parameter(Mandatory=$true)]
    [string]$RessourceGroupName,

    [Parameter(Mandatory=$true)]
    [string]$CosmosDbAccountName,

    [Parameter(Mandatory=$true)]
    [string]$DatabaseName,

    [Parameter(Mandatory=$true)]
    [string]$ContainerName,

    [Parameter(Mandatory=$true)]
    [string]$ConfigsPath,
    
    [Parameter(Mandatory=$true)]
    [string]$UploadResultsFile
)

# -----------------------------------------------------------------------
# Main script logic
# -----------------------------------------------------------------------

# Import Azure PowerShell modules
Import-Module Az.Accounts
Import-Module Az.CosmosDB

# Output parameters for debugging
Write-Output "Parameters:"
Write-Output "  Resource Group Name: $RessourceGroupName"
Write-Output "  Cosmos DB Account: $CosmosDbAccountName"
Write-Output "  Database Name: $DatabaseName"
Write-Output "  Container Name: $ContainerName"
Write-Output "  Configs Path: $ConfigsPath"
Write-Output "  Upload Results File: $UploadResultsFile"

# Verify configs folder exists
if (-not (Test-Path -Path $ConfigsPath)) {
    Write-Error "Configurations folder does not exist: $ConfigsPath"
    exit 1
}

# Verify results file exists
if (-not (Test-Path -Path $UploadResultsFile)) {
    Write-Error "Upload results file does not exist: $UploadResultsFile"
    exit 1
}

# Read the upload results CSV file
$uploadResults = Import-Csv -Path $UploadResultsFile
Write-Output "Found $($uploadResults.Count) upload results"

# Create a mapping of filenames to blob URLs
$blobUrlMap = @{}
foreach ($result in $uploadResults) {
    if ($result.Status -eq "Success") {
        # Get the base filename without extension
        $fileName = [System.IO.Path]::GetFileNameWithoutExtension($result.FileName)
        $blobUrlMap[$fileName] = $result.BlobUrl
    }
}
Write-Output "Created mapping for $($blobUrlMap.Count) successfully uploaded files"

# Get all JSON files in the configs folder
$jsonFiles = Get-ChildItem -Path $ConfigsPath -Filter "*.json" -Recurse
if ($jsonFiles.Count -eq 0) {
    Write-Warning "No JSON files found in the configurations folder: $ConfigsPath"
    exit 0
}
Write-Output "Found $($jsonFiles.Count) JSON files to update"

# Initialize results tracking
$updatedCount = 0
$uploadedCount = 0
$errorCount = 0
$results = @()

# Retrieve the Cosmos DB informations
$cosmosDbContext = Get-AzCosmosDBAccount -ResourceGroupName $RessourceGroupName -Name $CosmosDbAccountName
if ($null -eq $cosmosDbContext) {
    Write-Error "Failed to get Cosmos DB account context"
    exit 1
}

$cosmosDbUri = $cosmosDbContext.DocumentEndpoint
$cosmosDbKey = Get-AzCosmosDBAccountKey -ResourceGroupName $RessourceGroupName -Name $CosmosDbAccountName -Type "Keys" | Select-Object -ExpandProperty PrimaryMasterKey
$restEndpoint = "$cosmosDbUri/dbs/$DatabaseName/colls/$ContainerName/docs"
Write-Output "Rest endpoint for document: $restEndpoint"

# Process each JSON file
foreach ($jsonFile in $jsonFiles) {
    try {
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
        
        # Check if we have a matching image file
        if ($blobUrlMap.ContainsKey($baseFileName)) {
            $blobUrl = $blobUrlMap[$baseFileName]
            Write-Output "Found matching blob URL for $baseFileName"
            
            # Update the ImageUrl field
            if (Get-Member -InputObject $jsonContent -Name "ImageUrl" -MemberType Properties) {
                $jsonContent.ImageUrl = $blobUrl
                $updated = $true
            } else {
                Write-Warning "File $($jsonFile.Name) does not have an ImageUrl property"
                $updated = $false
            }
            
            if ($updated) {
                # Save the updated JSON file
                $jsonContent | ConvertTo-Json -Depth 10 | Set-Content -Path $jsonFile.FullName
                $updatedCount++
                Write-Output "Updated $($jsonFile.Name) with blob URL"
            }
        }
        else {
            Write-Warning "No matching blob URL found for $baseFileName"
            $updated = $false
        }
        
        # Always use upsert operation to create or replace the document
        $documentUri = "$restEndpoint/$documentId"
        
        # Calculate the date in UTC
        $dateUtc = [DateTime]::UtcNow.ToString("r")
        
        # Create a document
        $jsonString = $jsonContent | ConvertTo-Json -Depth 10
        
        # Create the authorization header for the upsert operation
        $authHeader = "type=master&ver=1.0&sig=" + [System.Web.HttpUtility]::UrlEncode(
            [System.Convert]::ToBase64String(
                [System.Security.Cryptography.HMACSHA256]::new(
                    [System.Convert]::FromBase64String($cosmosDbKey)
                ).ComputeHash(
                    [System.Text.Encoding]::UTF8.GetBytes("put`ndocs`n$ContainerName`n$documentId`n" + $dateUtc.ToLower())
                )
            )
        )

        # Create the headers with upsert flag
        $headers = @{
            "Authorization" = $authHeader
            "x-ms-version" = "2018-12-31"
            "x-ms-date" = $dateUtc
            "x-ms-documentdb-is-upsert" = "true"
        }
        
        # Send the document to Cosmos DB with upsert operation
        Write-Output "Upload document with ID: $documentId"
        $response = Invoke-RestMethod -Uri $documentUri -Method Put -Headers $headers -Body $jsonString -ContentType "application/json"
        
        $results += [PSCustomObject]@{
            FileName = $jsonFile.Name
            DocumentId = $documentId
            Status = "Success"
            Updated = $updated
        }
        
        Write-Output "Uploaded document to Cosmos DB with ID: $documentId"
        $uploadedCount++
    }
    catch {
        $results += [PSCustomObject]@{
            FileName = $jsonFile.Name
            DocumentId = $documentId
            Status = "Error: $_"
            Updated = $false
        }
        
        Write-Error "Failed to process $($jsonFile.Name): $_"
        $errorCount++
    }
}

# Summary
Write-Output "Update and upload summary:"
Write-Output "  Total JSON files: $($jsonFiles.Count)"
Write-Output "  Updated with blob URLs: $updatedCount"
Write-Output "  Uploaded to Cosmos DB: $uploadedCount"
Write-Output "  Failed: $errorCount"

# Export results to CSV
$results | Export-Csv -Path "json-upload-results.csv" -NoTypeInformation
