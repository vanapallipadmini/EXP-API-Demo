using Common.Constants;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SystemAPI.Services;

public class ExternalApiClient : IExternalApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IKeyVaultService _keyVaultService;
    private readonly ILogger<ExternalApiClient> _logger;
    private readonly string _baseUrl;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ExternalApiClient(
        HttpClient httpClient,
        IKeyVaultService keyVaultService,
        IConfiguration configuration,
        ILogger<ExternalApiClient> logger)
    {
        _httpClient = httpClient;
        _keyVaultService = keyVaultService;
        _logger = logger;
        _baseUrl = configuration[ConfigurationKeys.ExternalApi.BaseUrl]
            ?? throw new InvalidOperationException("External API base URL is not configured.");

        if (int.TryParse(configuration[ConfigurationKeys.ExternalApi.TimeoutSeconds], out var timeout))
        {
            _httpClient.Timeout = TimeSpan.FromSeconds(timeout);
        }
    }

    public async Task<TResponse?> GetAsync<TResponse>(string endpoint, CancellationToken cancellationToken = default)
    {
        try
        {
            var apiKey = await _keyVaultService.GetSecretAsync(
                ConfigurationKeys.KeyVault.ExternalApiKey, cancellationToken);

            var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/{endpoint}");
            request.Headers.Add("X-Api-Key", apiKey);

            _logger.LogInformation("Calling External API GET {Endpoint}", endpoint.Replace("\r", "").Replace("\n", ""));
            var response = await _httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<TResponse>(content, JsonOptions);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling External API GET {Endpoint}", endpoint.Replace("\r", "").Replace("\n", ""));
            throw new InvalidOperationException($"{ErrorMessages.ExternalApiError} Endpoint: {endpoint}", ex);
        }
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var apiKey = await _keyVaultService.GetSecretAsync(
                ConfigurationKeys.KeyVault.ExternalApiKey, cancellationToken);

            var json = JsonSerializer.Serialize(request);
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/{endpoint}")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            httpRequest.Headers.Add("X-Api-Key", apiKey);

            _logger.LogInformation("Calling External API POST {Endpoint}", endpoint.Replace("\r", "").Replace("\n", ""));
            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<TResponse>(content, JsonOptions);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling External API POST {Endpoint}", endpoint.Replace("\r", "").Replace("\n", ""));
            throw new InvalidOperationException($"{ErrorMessages.ExternalApiError} Endpoint: {endpoint}", ex);
        }
    }
}
