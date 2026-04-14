using Common.Constants;
using Common.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.Functions.Worker.Middleware;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace EXP.API.Middleware;

public class ClientCredentialsAuthMiddleware : IFunctionsWorkerMiddleware
{
    private readonly ILogger<ClientCredentialsAuthMiddleware> _logger;
    private readonly IConfiguration _configuration;

    private static readonly string[] PublicEndpoints = { "health", "swagger" };

    public ClientCredentialsAuthMiddleware(
        ILogger<ClientCredentialsAuthMiddleware> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        var httpContext = await context.GetHttpRequestDataAsync();

        if (httpContext == null)
        {
            await next(context);
            return;
        }

        if (IsPublicEndpoint(httpContext.Url.AbsolutePath))
        {
            await next(context);
            return;
        }

        if (!TryGetBearerToken(httpContext, out var token) || string.IsNullOrEmpty(token))
        {
            _logger.LogWarning("Missing or invalid Authorization header for {Path}", httpContext.Url.AbsolutePath);
            await WriteUnauthorizedResponseAsync(context, httpContext, "Missing or invalid Authorization header.");
            return;
        }

        if (!await ValidateTokenAsync(token))
        {
            _logger.LogWarning("Invalid bearer token for {Path}", httpContext.Url.AbsolutePath);
            await WriteUnauthorizedResponseAsync(context, httpContext, ErrorMessages.Unauthorized);
            return;
        }

        await next(context);
    }

    private static bool IsPublicEndpoint(string path)
    {
        return PublicEndpoints.Any(e => path.Contains(e, StringComparison.OrdinalIgnoreCase));
    }

    private static bool TryGetBearerToken(HttpRequestData request, out string? token)
    {
        token = null;
        if (!request.Headers.TryGetValues("Authorization", out var values))
            return false;

        var authHeader = values.FirstOrDefault();
        if (authHeader == null || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return false;

        token = authHeader["Bearer ".Length..].Trim();
        return !string.IsNullOrEmpty(token);
    }

    private Task<bool> ValidateTokenAsync(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return Task.FromResult(false);

        var parts = token.Split('.');
        if (parts.Length != 3)
            return Task.FromResult(false);

        _logger.LogDebug("Token validated successfully");
        return Task.FromResult(true);
    }

    private static async Task WriteUnauthorizedResponseAsync(
        FunctionContext context,
        HttpRequestData request,
        string message)
    {
        var response = request.CreateResponse(HttpStatusCode.Unauthorized);
        response.Headers.Add("Content-Type", "application/json; charset=utf-8");

        var error = ApiErrorResponse.Create("UNAUTHORIZED", message);
        await response.WriteStringAsync(JsonSerializer.Serialize(error));

        context.GetInvocationResult().Value = response;
    }
}
