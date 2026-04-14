using Common.Models;
using EXP.API.Models;
using EXP.API.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace EXP.API.Functions;

public class DataProcessingFunction
{
    private readonly ILogger<DataProcessingFunction> _logger;
    private readonly ISystemApiClient _systemApiClient;
    private readonly IBlobStorageService _blobStorageService;
    private readonly IKeyVaultService _keyVaultService;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public DataProcessingFunction(
        ILogger<DataProcessingFunction> logger,
        ISystemApiClient systemApiClient,
        IBlobStorageService blobStorageService,
        IKeyVaultService keyVaultService)
    {
        _logger = logger;
        _systemApiClient = systemApiClient;
        _blobStorageService = blobStorageService;
        _keyVaultService = keyVaultService;
    }

    [Function("ProcessData")]
    public async Task<HttpResponseData> ProcessData(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "data/process")] HttpRequestData req,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("ProcessData function triggered at {Time}", DateTime.UtcNow);

        try
        {
            var body = await req.ReadAsStringAsync() ?? string.Empty;
            var request = JsonSerializer.Deserialize<ProcessDataRequest>(body, JsonOptions);

            if (request == null)
            {
                return await CreateResponseAsync(req, HttpStatusCode.BadRequest,
                    ApiResponse<object>.Fail("Invalid request body.", "BAD_REQUEST"));
            }

            var jwtToken = await _keyVaultService.GetSecretAsync("SystemApi--JwtToken", cancellationToken);

            var systemData = await _systemApiClient.PostAsync<ProcessDataRequest, object>(
                "api/systemdata/process",
                request,
                jwtToken,
                cancellationToken);

            if (request.PersistToBlob)
            {
                var blobName = $"{request.CorrelationId ?? Guid.NewGuid().ToString()}.json";
                await _blobStorageService.UploadBlobAsync(blobName, JsonSerializer.Serialize(systemData, JsonOptions), cancellationToken);
                _logger.LogInformation("Data persisted to blob {BlobName}", blobName);
            }

            return await CreateResponseAsync(req, HttpStatusCode.OK,
                ApiResponse<object>.Ok(systemData!, request.CorrelationId));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing data request");
            return await CreateResponseAsync(req, HttpStatusCode.InternalServerError,
                ApiResponse<object>.Fail("An error occurred while processing the request.", "INTERNAL_ERROR"));
        }
    }

    [Function("GetData")]
    public async Task<HttpResponseData> GetData(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "data/{id}")] HttpRequestData req,
        string id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("GetData function triggered for id {Id}", id);

        try
        {
            var jwtToken = await _keyVaultService.GetSecretAsync("SystemApi--JwtToken", cancellationToken);

            var data = await _systemApiClient.GetAsync<object>(
                $"api/systemdata/{id}",
                jwtToken,
                cancellationToken);

            if (data == null)
            {
                return await CreateResponseAsync(req, HttpStatusCode.NotFound,
                    ApiResponse<object>.Fail($"Data with id '{id}' not found.", "NOT_FOUND"));
            }

            return await CreateResponseAsync(req, HttpStatusCode.OK,
                ApiResponse<object>.Ok(data));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving data with id {Id}", id);
            return await CreateResponseAsync(req, HttpStatusCode.InternalServerError,
                ApiResponse<object>.Fail("An error occurred while retrieving data.", "INTERNAL_ERROR"));
        }
    }

    [Function("HealthCheck")]
    public async Task<HttpResponseData> HealthCheck(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "health")] HttpRequestData req,
        CancellationToken cancellationToken)
    {
        var response = req.CreateResponse(HttpStatusCode.OK);
        response.Headers.Add("Content-Type", "application/json; charset=utf-8");
        await response.WriteStringAsync(JsonSerializer.Serialize(new { status = "healthy", timestamp = DateTime.UtcNow }));
        return response;
    }

    private static async Task<HttpResponseData> CreateResponseAsync<T>(
        HttpRequestData req,
        HttpStatusCode statusCode,
        ApiResponse<T> data)
    {
        var response = req.CreateResponse(statusCode);
        response.Headers.Add("Content-Type", "application/json; charset=utf-8");
        await response.WriteStringAsync(JsonSerializer.Serialize(data, JsonOptions));
        return response;
    }
}
