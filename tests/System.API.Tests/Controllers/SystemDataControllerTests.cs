using Common.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using SystemAPI.Controllers;
using SystemAPI.Models;
using SystemAPI.Services;
using Xunit;

namespace System.API.Tests.Controllers;

public class SystemDataControllerTests
{
    private readonly Mock<IExternalApiClient> _mockExternalApiClient;
    private readonly Mock<ILogger<SystemDataController>> _mockLogger;
    private readonly SystemDataController _controller;

    public SystemDataControllerTests()
    {
        _mockExternalApiClient = new Mock<IExternalApiClient>();
        _mockLogger = new Mock<ILogger<SystemDataController>>();
        _controller = new SystemDataController(_mockExternalApiClient.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetData_ReturnsOk_WhenDataExists()
    {
        var testData = new { Id = "test-id", Value = "test-value" };
        _mockExternalApiClient
            .Setup(c => c.GetAsync<object>("data/test-id", It.IsAny<CancellationToken>()))
            .ReturnsAsync(testData);

        var result = await _controller.GetData("test-id", CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<SystemDataResponse>(okResult.Value);
        Assert.Equal("test-id", response.Id);
        Assert.Equal("Retrieved", response.Status);
    }

    [Fact]
    public async Task GetData_ReturnsNotFound_WhenDataDoesNotExist()
    {
        _mockExternalApiClient
            .Setup(c => c.GetAsync<object>("data/unknown-id", It.IsAny<CancellationToken>()))
            .ReturnsAsync((object?)null);

        var result = await _controller.GetData("unknown-id", CancellationToken.None);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetData_Returns500_OnException()
    {
        _mockExternalApiClient
            .Setup(c => c.GetAsync<object>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Connection failed"));

        var result = await _controller.GetData("test-id", CancellationToken.None);

        var statusResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusResult.StatusCode);
    }

    [Fact]
    public async Task ProcessData_ReturnsBadRequest_WhenDataTypeIsEmpty()
    {
        var request = new SystemDataRequest { DataType = string.Empty };

        var result = await _controller.ProcessData(request, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task ProcessData_ReturnsOk_WhenRequestIsValid()
    {
        var request = new SystemDataRequest
        {
            DataType = "TestType",
            CorrelationId = "test-correlation-id"
        };

        _mockExternalApiClient
            .Setup(c => c.PostAsync<SystemDataRequest, object>("data/process", request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new { status = "processed" });

        var result = await _controller.ProcessData(request, CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<SystemDataResponse>(okResult.Value);
        Assert.Equal("TestType", response.DataType);
        Assert.Equal("Processed", response.Status);
        Assert.Equal("test-correlation-id", response.CorrelationId);
    }

    [Fact]
    public async Task ProcessData_Returns500_OnException()
    {
        var request = new SystemDataRequest { DataType = "TestType" };

        _mockExternalApiClient
            .Setup(c => c.PostAsync<SystemDataRequest, object>(It.IsAny<string>(), It.IsAny<SystemDataRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("External API error"));

        var result = await _controller.ProcessData(request, CancellationToken.None);

        var statusResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusResult.StatusCode);
    }

    [Fact]
    public void Health_ReturnsOk()
    {
        var result = _controller.Health();

        Assert.IsType<OkObjectResult>(result);
    }
}
