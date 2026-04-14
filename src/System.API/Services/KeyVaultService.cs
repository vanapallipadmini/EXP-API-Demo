using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Common.Constants;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace SystemAPI.Services;

public class KeyVaultService : IKeyVaultService
{
    private readonly SecretClient _secretClient;
    private readonly ILogger<KeyVaultService> _logger;

    public KeyVaultService(IConfiguration configuration, ILogger<KeyVaultService> logger)
    {
        _logger = logger;

        var keyVaultUri = configuration[ConfigurationKeys.Azure.KeyVaultUri]
            ?? throw new InvalidOperationException("KeyVault URI is not configured.");

        var credential = new DefaultAzureCredential();
        _secretClient = new SecretClient(new Uri(keyVaultUri), credential);
    }

    public async Task<string> GetSecretAsync(string secretName, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving secret {SecretName} from KeyVault", secretName);
            var response = await _secretClient.GetSecretAsync(secretName, cancellationToken: cancellationToken);
            return response.Value.Value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve secret {SecretName} from KeyVault", secretName);
            throw new InvalidOperationException($"{ErrorMessages.KeyVaultError} Secret: {secretName}", ex);
        }
    }

    public async Task SetSecretAsync(string secretName, string secretValue, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Setting secret {SecretName} in KeyVault", secretName);
            await _secretClient.SetSecretAsync(secretName, secretValue, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to set secret {SecretName} in KeyVault", secretName);
            throw new InvalidOperationException($"{ErrorMessages.KeyVaultError} Secret: {secretName}", ex);
        }
    }
}
