namespace Common.Constants;

public static class ErrorMessages
{
    public const string Unauthorized = "Unauthorized: Invalid or missing credentials.";
    public const string Forbidden = "Forbidden: You do not have permission to access this resource.";
    public const string NotFound = "The requested resource was not found.";
    public const string InternalServerError = "An internal server error occurred. Please try again later.";
    public const string BadRequest = "The request is invalid or malformed.";
    public const string ServiceUnavailable = "The service is temporarily unavailable. Please try again later.";
    public const string TokenExpired = "The authentication token has expired.";
    public const string InvalidToken = "The authentication token is invalid.";
    public const string KeyVaultError = "Failed to retrieve secret from Azure Key Vault.";
    public const string BlobStorageError = "Failed to access Azure Blob Storage.";
    public const string ExternalApiError = "Failed to communicate with the external API.";
    public const string SystemApiError = "Failed to communicate with the System API.";
}
