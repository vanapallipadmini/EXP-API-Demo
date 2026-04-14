namespace Common.Constants;

public static class ConfigurationKeys
{
    public static class KeyVault
    {
        public const string Uri = "KeyVault:Uri";
        public const string SystemApiClientId = "SystemApi:ClientId";
        public const string SystemApiClientSecret = "SystemApi:ClientSecret";
        public const string ExternalApiBaseUrl = "ExternalApi:BaseUrl";
        public const string ExternalApiKey = "ExternalApi:ApiKey";
        public const string JwtSigningKey = "Jwt:SigningKey";
    }

    public static class Azure
    {
        public const string KeyVaultUri = "AZURE_KEYVAULT_URI";
        public const string StorageAccountUri = "AZURE_STORAGE_URI";
        public const string BlobContainerName = "AZURE_BLOB_CONTAINER";
        public const string ManagedIdentityClientId = "AZURE_CLIENT_ID";
        public const string TenantId = "AZURE_TENANT_ID";
    }

    public static class Authentication
    {
        public const string Authority = "Authentication:Authority";
        public const string Audience = "Authentication:Audience";
        public const string Issuer = "Authentication:Issuer";
        public const string TokenEndpoint = "Authentication:TokenEndpoint";
        public const string ClientId = "Authentication:ClientId";
        public const string ClientSecret = "Authentication:ClientSecret";
    }

    public static class SystemApi
    {
        public const string BaseUrl = "SystemApi:BaseUrl";
        public const string TimeoutSeconds = "SystemApi:TimeoutSeconds";
    }

    public static class ExternalApi
    {
        public const string BaseUrl = "ExternalApi:BaseUrl";
        public const string TimeoutSeconds = "ExternalApi:TimeoutSeconds";
    }
}
