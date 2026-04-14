# Setup Guide

## Prerequisites

- .NET 8 SDK
- Azure CLI
- Azure subscription
- Visual Studio 2022 or VS Code

## Local Development Setup

### 1. Clone the repository

```bash
git clone <repository-url>
cd EXP-API-Demo
```

### 2. Restore packages

```bash
dotnet restore EXP-API-Demo.sln
```

### 3. Configure local settings

For **EXP.API**, update `src/EXP.API/local.settings.json`:
```json
{
  "Values": {
    "AZURE_KEYVAULT_URI": "https://your-keyvault.vault.azure.net/",
    "AZURE_STORAGE_URI": "https://yourstorage.blob.core.windows.net",
    "SystemApi__BaseUrl": "https://localhost:7001"
  }
}
```

For **System.API**, update `src/System.API/appsettings.Development.json`:
```json
{
  "AZURE_KEYVAULT_URI": "https://your-keyvault.vault.azure.net/",
  "SystemApi": {
    "ServicePrincipal": {
      "TenantId": "your-tenant-id",
      "ClientId": "your-client-id"
    }
  }
}
```

### 4. Azure Authentication for local dev

```bash
az login
az account set --subscription <subscription-id>
```

### 5. Build and run

```bash
dotnet build EXP-API-Demo.sln
```

Run System.API:
```bash
cd src/System.API
dotnet run
```

Run EXP.API:
```bash
cd src/EXP.API
func start
```

## Running Tests

```bash
dotnet test EXP-API-Demo.sln --configuration Release
```
