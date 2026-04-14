#!/usr/bin/env pwsh
param(
    [Parameter(Mandatory=$true)]
    [string]$ResourceGroupName,

    [Parameter(Mandatory=$false)]
    [string]$Location = "eastus",

    [Parameter(Mandatory=$false)]
    [string]$Environment = "dev",

    [Parameter(Mandatory=$false)]
    [string]$ParametersFile = "./parameters.json"
)

$ErrorActionPreference = "Stop"

Write-Host "Deploying Azure Infrastructure..." -ForegroundColor Cyan
Write-Host "Resource Group: $ResourceGroupName" -ForegroundColor Yellow
Write-Host "Location: $Location" -ForegroundColor Yellow
Write-Host "Environment: $Environment" -ForegroundColor Yellow

# Check if resource group exists, create if not
$rg = az group show --name $ResourceGroupName 2>$null
if (-not $rg) {
    Write-Host "Creating resource group $ResourceGroupName..." -ForegroundColor Yellow
    az group create --name $ResourceGroupName --location $Location
}

# Deploy Bicep template
Write-Host "Deploying Bicep template..." -ForegroundColor Cyan
$deploymentOutput = az deployment group create `
    --resource-group $ResourceGroupName `
    --template-file "./azure-infrastructure.bicep" `
    --parameters "@$ParametersFile" `
    --parameters environment=$Environment `
    --output json | ConvertFrom-Json

if ($LASTEXITCODE -ne 0) {
    Write-Error "Deployment failed!"
    exit 1
}

Write-Host "Deployment successful!" -ForegroundColor Green
Write-Host "Outputs:" -ForegroundColor Cyan
$deploymentOutput.properties.outputs | ConvertTo-Json
