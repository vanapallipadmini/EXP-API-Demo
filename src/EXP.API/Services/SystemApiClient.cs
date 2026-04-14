using Common.Constants;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace EXP.API.Services;

public class SystemApiClient : ISystemApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<SystemApiClient> _logger;
    private readonly string _baseUrl;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public SystemApiClient(HttpClient httpClient, IConfiguration configuration, ILogger<SystemApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _baseUrl = configuration[ConfigurationKeys.SystemApi.BaseUrl]
            ?? throw new InvalidOperationException("System API base URL is not configured.");

        if (int.TryParse(configuration[ConfigurationKeys.SystemApi.TimeoutSeconds], out var timeout))
        {
            _httpClient.Timeout = TimeSpan.FromSeconds(timeout);
        }
    }

    public async Task<TResponse?> GetAsync<TResponse>(string endpoint, string jwtToken, CancellationToken cancellationToken = default)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/{endpoint}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

            _logger.LogInformation("Calling System API GET {Endpoint}", endpoint);
            var response = await _httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<TResponse>(content, JsonOptions);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling System API GET {Endpoint}", endpoint);
            throw new InvalidOperationException($"{ErrorMessages.SystemApiError} Endpoint: {endpoint}", ex);
        }
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest request, string jwtToken, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(request);
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/{endpoint}")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

            _logger.LogInformation("Calling System API POST {Endpoint}", endpoint);
            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<TResponse>(content, JsonOptions);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling System API POST {Endpoint}", endpoint);
            throw new InvalidOperationException($"{ErrorMessages.SystemApiError} Endpoint: {endpoint}", ex);
        }
    }
}
