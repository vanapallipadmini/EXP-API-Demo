# Deployment Guide

## Prerequisites

- Azure CLI installed and authenticated
- GitHub Actions secrets configured
- Azure resource group created

## GitHub Actions Secrets Required

| Secret | Description |
|--------|-------------|
| `AZURE_CREDENTIALS` | Azure service principal credentials (JSON) |
| `AZURE_RESOURCE_GROUP` | Target resource group name |
| `FUNCTION_APP_NAME` | Azure Function App name |
| `WEB_APP_NAME` | Azure Web App name |
| `CODECOV_TOKEN` | Codecov.io token (optional) |

## Infrastructure Deployment

### Using PowerShell script

```powershell
cd infra
./deploy.ps1 -ResourceGroupName "rg-expapi-dev" -Location "eastus" -Environment "dev"
```

### Using Azure CLI directly

```bash
az deployment group create \
  --resource-group rg-expapi-dev \
  --template-file infra/azure-infrastructure.bicep \
  --parameters infra/parameters.json \
  --parameters environment=dev
```

## Application Deployment

### Manual deployment

```bash
# Build and publish EXP.API
dotnet publish src/EXP.API/EXP.API.csproj -c Release -o ./publish/exp-api

# Build and publish System.API
dotnet publish src/System.API/System.API.csproj -c Release -o ./publish/system-api

# Deploy to Azure
az functionapp deployment source config-zip \
  --resource-group rg-expapi-dev \
  --name func-expapi-dev \
  --src ./publish/exp-api.zip

az webapp deploy \
  --resource-group rg-expapi-dev \
  --name app-expapi-dev \
  --src-path ./publish/system-api.zip
```

## Post-Deployment Configuration

After infrastructure deployment, add these secrets to Key Vault:

```bash
# JWT signing key for System.API
az keyvault secret set --vault-name kv-expapi-dev \
  --name "Jwt--SigningKey" --value "<your-signing-key>"

# System API JWT token for EXP.API to use
az keyvault secret set --vault-name kv-expapi-dev \
  --name "SystemApi--JwtToken" --value "<jwt-token>"

# External API key
az keyvault secret set --vault-name kv-expapi-dev \
  --name "ExternalApi--ApiKey" --value "<api-key>"
```
