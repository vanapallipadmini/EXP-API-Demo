using Common.Constants;
using EXP.API.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;
using System.Text.Json;
using Xunit;

namespace EXP.API.Tests.Services;

public class SystemApiClientTests
{
    private readonly Mock<ILogger<SystemApiClient>> _mockLogger;
    private readonly Mock<IConfiguration> _mockConfiguration;

    public SystemApiClientTests()
    {
        _mockLogger = new Mock<ILogger<SystemApiClient>>();
        _mockConfiguration = new Mock<IConfiguration>();
        _mockConfiguration
            .Setup(c => c[ConfigurationKeys.SystemApi.BaseUrl])
            .Returns("https://test-system-api.azurewebsites.net");
    }

    [Fact]
    public void SystemApiClient_ThrowsException_WhenBaseUrlNotConfigured()
    {
        var config = new Mock<IConfiguration>();
        config.Setup(c => c[ConfigurationKeys.SystemApi.BaseUrl]).Returns((string?)null);

        Assert.Throws<InvalidOperationException>(() =>
            new SystemApiClient(new HttpClient(), config.Object, _mockLogger.Object));
    }

    [Fact]
    public async Task GetAsync_ThrowsInvalidOperationException_OnHttpRequestException()
    {
        var handler = new TestHttpMessageHandler(req =>
            throw new HttpRequestException("Connection refused"));

        var httpClient = new HttpClient(handler);
        var client = new SystemApiClient(httpClient, _mockConfiguration.Object, _mockLogger.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.GetAsync<object>("test/endpoint", "test-token"));
    }

    [Fact]
    public async Task PostAsync_ThrowsInvalidOperationException_OnHttpRequestException()
    {
        var handler = new TestHttpMessageHandler(req =>
            throw new HttpRequestException("Connection refused"));

        var httpClient = new HttpClient(handler);
        var client = new SystemApiClient(httpClient, _mockConfiguration.Object, _mockLogger.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.PostAsync<object, object>("test/endpoint", new { data = "test" }, "test-token"));
    }

    [Fact]
    public async Task GetAsync_ReturnsDeserialized_WhenSuccessful()
    {
        var expected = new { Id = "123", Name = "Test" };
        var json = JsonSerializer.Serialize(expected);

        var handler = new TestHttpMessageHandler(req =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
            });

        var httpClient = new HttpClient(handler);
        var client = new SystemApiClient(httpClient, _mockConfiguration.Object, _mockLogger.Object);

        var result = await client.GetAsync<JsonElement>("test/endpoint", "test-token");

        Assert.True(result.ValueKind != JsonValueKind.Undefined);
    }
}

public class TestHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;

    public TestHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler)
    {
        _handler = handler;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        return Task.FromResult(_handler(request));
    }
}
