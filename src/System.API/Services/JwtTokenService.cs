using Common.Constants;
using Microsoft.Identity.Client;
using SystemAPI.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace SystemAPI.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly ILogger<JwtTokenService> _logger;
    private readonly IKeyVaultService _keyVaultService;
    private readonly IConfiguration _configuration;

    public JwtTokenService(
        IConfiguration configuration,
        IKeyVaultService keyVaultService,
        ILogger<JwtTokenService> logger)
    {
        _configuration = configuration;
        _keyVaultService = keyVaultService;
        _logger = logger;

        var tenantId = configuration["SystemApi:ServicePrincipal:TenantId"]
            ?? throw new InvalidOperationException("TenantId is not configured.");
        var clientId = configuration["SystemApi:ServicePrincipal:ClientId"]
            ?? throw new InvalidOperationException("ClientId is not configured.");

        _ = ConfidentialClientApplicationBuilder
            .Create(clientId)
            .WithTenantId(tenantId)
            .WithClientSecret("placeholder")
            .Build();
    }

    public async Task<JwtTokenResponse> GetTokenAsync(string scope, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Acquiring JWT token for scope {Scope}", scope);

            var clientSecret = await _keyVaultService.GetSecretAsync(
                ConfigurationKeys.KeyVault.JwtSigningKey, cancellationToken);

            var tenantId = _configuration["SystemApi:ServicePrincipal:TenantId"]!;
            var clientId = _configuration["SystemApi:ServicePrincipal:ClientId"]!;

            var app = ConfidentialClientApplicationBuilder
                .Create(clientId)
                .WithTenantId(tenantId)
                .WithClientSecret(clientSecret)
                .Build();

            var result = await app
                .AcquireTokenForClient(new[] { scope })
                .ExecuteAsync(cancellationToken);

            return new JwtTokenResponse
            {
                AccessToken = result.AccessToken,
                TokenType = "Bearer",
                ExpiresIn = (int)(result.ExpiresOn - DateTimeOffset.UtcNow).TotalSeconds,
                Scope = scope
            };
        }
        catch (MsalServiceException ex)
        {
            _logger.LogError(ex, "MSAL error acquiring token for scope {Scope}", scope);
            throw new InvalidOperationException($"Failed to acquire JWT token: {ex.Message}", ex);
        }
    }
}
