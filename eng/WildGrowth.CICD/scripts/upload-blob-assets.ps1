#!/usr/bin/env pwsh
# Script to upload assets to Azure Storage Account 

# -----------------------------------------------------------------------
# Parameters
# -----------------------------------------------------------------------

param (
    [Parameter(Mandatory = $true)]
    [string]$ResourceGroupName,

    [Parameter(Mandatory = $true)]
    [string]$StorageAccountName,

    [Parameter(Mandatory = $true)]
    [string]$ContainerName,

    [Parameter(Mandatory = $true)]
    [string]$AssetsFolderPath
)

# -----------------------------------------------------------------------
# Helper functions
# -----------------------------------------------------------------------

# Helper function to get MIME type based on file extension
function Get-MimeType {
    param (
        [Parameter(Mandatory = $true)]
        [string]$FileName
    )

    $extension = [System.IO.Path]::GetExtension($FileName).ToLower()
    
    switch ($extension) {
        ".jpg" { return "image/jpeg" }
        ".jpeg" { return "image/jpeg" }
        ".png" { return "image/png" }
        ".gif" { return "image/gif" }
        ".bmp" { return "image/bmp" }
        ".svg" { return "image/svg+xml" }
        ".webp" { return "image/webp" }
        ".pdf" { return "application/pdf" }
        ".zip" { return "application/zip" }
        ".json" { return "application/json" }
        ".txt" { return "text/plain" }
        ".html" { return "text/html" }
        ".css" { return "text/css" }
        ".js" { return "application/javascript" }
        default { return "application/octet-stream" }
    }
}

# -----------------------------------------------------------------------
# Setup
# -----------------------------------------------------------------------

# Import Azure PowerShell modules
Import-Module Az.Accounts
Import-Module Az.Storage

# Output parameters for debugging
Write-Output "Parameters:"
Write-Output "  Resource Group Name: $ResourceGroupName"
Write-Output "  Storage Account: $StorageAccountName"
Write-Output "  Container: $ContainerName"
Write-Output "  Assets Folder: $AssetsFolderPath"

# Verify assets folder exists
if (-not (Test-Path -Path $AssetsFolderPath)) {
    Write-Error "Assets folder does not exist: $AssetsFolderPath"
    exit 1
}

# Get all files in the assets folder
$assetFiles = Get-ChildItem -Path $AssetsFolderPath -File -Recurse
if ($assetFiles.Count -eq 0) {
    Write-Warning "No files found in the assets folder: $AssetsFolderPath"
    exit 0
}
Write-Output "Found $($assetFiles.Count) files to upload"

# Get storage account context
$storageContext = (Get-AzStorageAccount -ResourceGroupName $ResourceGroupName -Name $StorageAccountName).Context
if ($null -eq $storageContext) {
    Write-Error "Failed to get storage account context"
    exit 1
}

# Ensure container exists
$container = Get-AzStorageContainer -Name $ContainerName -Context $storageContext -ErrorAction SilentlyContinue
if ($null -eq $container) {
    Write-Error "Failed to get blob container context"
    exit 1
}

# -----------------------------------------------------------------------
# Upload files to the container
# -----------------------------------------------------------------------

$uploadCount = 0
$errorCount = 0
$results = @()

foreach ($file in $assetFiles) {
    try {
        $blobProperties = @{
            File       = $file.FullName
            Container  = $ContainerName
            Blob       = $file.Name
            Context    = $storageContext
            Force      = true
            Properties = @{
                ContentType = Get-MimeType -FileName $file.Name
            }
        }

        $blob = Set-AzStorageBlobContent @blobProperties

        $blobUrl = $blob.ICloudBlob.Uri.AbsoluteUri
        
        $results += [PSCustomObject]@{
            FileName     = $file.Name
            BlobUrl      = $blobUrl
            IsSuccess    = $true
            ErrorMessage = $null
        }
        
        Write-Output "Uploaded: $($file.Name) -> $blobUrl"
        $uploadCount++
    }
    catch {
        $results += [PSCustomObject]@{
            FileName     = $file.Name
            BlobUrl      = ""
            IsSuccess    = $false
            ErrorMessage = "Error: $_"
        }
        
        Write-Error "Failed to upload $($file.Name): $_"
        $errorCount++
    }
}

# -----------------------------------------------------------------------
# Output Results
# -----------------------------------------------------------------------

# Summary
Write-Output "Upload summary:"
Write-Output "  Total files: $($assetFiles.Count)"
Write-Output "  Uploaded: $uploadCount"
Write-Output "  Failed: $errorCount"

# Convert results to JSON and store as Azure DevOps variable
$jsonResults = $results | ConvertTo-Json -Compress
Write-Output "##vso[task.setvariable variable=BlobUploadResults;isOutput=true]$jsonResults"
