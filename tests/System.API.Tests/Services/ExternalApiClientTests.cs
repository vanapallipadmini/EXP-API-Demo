using Common.Constants;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using SystemAPI.Services;
using System.Net;
using System.Text.Json;
using Xunit;

namespace System.API.Tests.Services;

public class ExternalApiClientTests
{
    private readonly Mock<IKeyVaultService> _mockKeyVaultService;
    private readonly Mock<ILogger<ExternalApiClient>> _mockLogger;
    private readonly Mock<IConfiguration> _mockConfiguration;

    public ExternalApiClientTests()
    {
        _mockKeyVaultService = new Mock<IKeyVaultService>();
        _mockLogger = new Mock<ILogger<ExternalApiClient>>();
        _mockConfiguration = new Mock<IConfiguration>();
        _mockConfiguration
            .Setup(c => c[ConfigurationKeys.ExternalApi.BaseUrl])
            .Returns("https://external-api.example.com");
    }

    [Fact]
    public void ExternalApiClient_ThrowsException_WhenBaseUrlNotConfigured()
    {
        var config = new Mock<IConfiguration>();
        config.Setup(c => c[ConfigurationKeys.ExternalApi.BaseUrl]).Returns((string?)null);

        Assert.Throws<InvalidOperationException>(() =>
            new ExternalApiClient(new HttpClient(), _mockKeyVaultService.Object, config.Object, _mockLogger.Object));
    }

    [Fact]
    public async Task GetAsync_ThrowsException_OnHttpError()
    {
        _mockKeyVaultService
            .Setup(k => k.GetSecretAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("test-api-key");

        var handler = new TestHttpHandler(req =>
            throw new HttpRequestException("Connection refused"));

        var httpClient = new HttpClient(handler);
        var client = new ExternalApiClient(httpClient, _mockKeyVaultService.Object, _mockConfiguration.Object, _mockLogger.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.GetAsync<object>("test/endpoint"));
    }

    [Fact]
    public async Task GetAsync_ReturnsResult_WhenSuccessful()
    {
        _mockKeyVaultService
            .Setup(k => k.GetSecretAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("test-api-key");

        var expected = new { Id = "123" };
        var json = JsonSerializer.Serialize(expected);

        var handler = new TestHttpHandler(req =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
            });

        var httpClient = new HttpClient(handler);
        var client = new ExternalApiClient(httpClient, _mockKeyVaultService.Object, _mockConfiguration.Object, _mockLogger.Object);

        var result = await client.GetAsync<JsonElement>("test/endpoint");

        Assert.True(result.ValueKind != JsonValueKind.Undefined);
    }
}

public class TestHttpHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;

    public TestHttpHandler(Func<HttpRequestMessage, HttpResponseMessage> handler)
    {
        _handler = handler;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        return Task.FromResult(_handler(request));
    }
}
