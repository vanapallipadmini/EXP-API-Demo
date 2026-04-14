using Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SystemAPI.Models;
using SystemAPI.Services;

namespace SystemAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SystemDataController : ControllerBase
{
    private readonly IExternalApiClient _externalApiClient;
    private readonly ILogger<SystemDataController> _logger;

    public SystemDataController(
        IExternalApiClient externalApiClient,
        ILogger<SystemDataController> logger)
    {
        _externalApiClient = externalApiClient;
        _logger = logger;
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SystemDataResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetData(string id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting system data for id {Id}", id.Replace("\r", "").Replace("\n", ""));

        try
        {
            var data = await _externalApiClient.GetAsync<object>($"data/{id}", cancellationToken);

            if (data == null)
            {
                return NotFound(ApiErrorResponse.Create("NOT_FOUND", $"Data with id '{id}' was not found."));
            }

            var response = new SystemDataResponse
            {
                Id = id,
                DataType = "ExternalData",
                Status = "Retrieved",
                Result = data,
                ProcessedAt = DateTime.UtcNow
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving system data for id {Id}", id.Replace("\r", "").Replace("\n", ""));
            return StatusCode(500, ApiErrorResponse.Create("INTERNAL_ERROR", "An error occurred while retrieving data."));
        }
    }

    [HttpPost("process")]
    [ProducesResponseType(typeof(SystemDataResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ProcessData([FromBody] SystemDataRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processing system data of type {DataType}", request.DataType.Replace("\r", "").Replace("\n", ""));

        if (string.IsNullOrEmpty(request.DataType))
        {
            return BadRequest(ApiErrorResponse.Create("BAD_REQUEST", "DataType is required."));
        }

        try
        {
            var externalResult = await _externalApiClient.PostAsync<SystemDataRequest, object>(
                "data/process", request, cancellationToken);

            var response = new SystemDataResponse
            {
                Id = Guid.NewGuid().ToString(),
                DataType = request.DataType,
                Status = "Processed",
                Result = externalResult,
                CorrelationId = request.CorrelationId,
                ProcessedAt = DateTime.UtcNow
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing system data of type {DataType}", request.DataType.Replace("\r", "").Replace("\n", ""));
            return StatusCode(500, ApiErrorResponse.Create("INTERNAL_ERROR", "An error occurred while processing data."));
        }
    }

    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", service = "System API", timestamp = DateTime.UtcNow });
    }
}
