# Architecture Overview

## Solution Structure

This solution demonstrates an enterprise-grade .NET 8 architecture with two APIs:

- **EXP.API**: Azure Functions App (isolated worker model) acting as an experience layer
- **System.API**: ASP.NET Core Web API acting as a system/integration layer
- **Common**: Shared library with constants, models, and utilities

## Architecture Diagram

```
[Client]
   |
   v
[EXP.API - Azure Functions]  <-- Bearer Token Auth (Client Credentials)
   |
   | JWT Token (from Key Vault)
   v
[System.API - ASP.NET Core]  <-- JWT Bearer Auth
   |
   | API Key (from Key Vault)
   v
[External API]
   
[Azure Key Vault] <-- All secrets stored here
[Azure Blob Storage] <-- Data persistence
[Application Insights] <-- Monitoring & telemetry
```

## Key Design Decisions

### 1. Authentication Flow
- Clients authenticate to EXP.API using Bearer tokens (client credentials flow)
- EXP.API retrieves a JWT token from Key Vault to authenticate to System.API
- System.API uses JWT Bearer authentication with Azure AD

### 2. Secret Management
- All secrets stored in Azure Key Vault
- Managed Identity used for Key Vault access (no credentials in config)
- DefaultAzureCredential supports both local dev and production

### 3. Configuration Hierarchy
```
Environment Variables
  └── Azure Key Vault (via Azure Extensions)
       └── appsettings.json (fallback)
```

### 4. Error Handling
- Structured error responses using ApiErrorResponse
- Correlation IDs for request tracing
- Centralized logging via Application Insights

## Security Considerations

- Managed Identity for all Azure service authentication
- No secrets in source code or configuration files
- HTTPS enforced on all endpoints
- Token validation with proper issuer/audience checks
