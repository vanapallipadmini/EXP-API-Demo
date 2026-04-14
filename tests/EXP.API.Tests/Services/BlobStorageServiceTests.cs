using Common.Constants;
using EXP.API.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace EXP.API.Tests.Services;

public class BlobStorageServiceTests
{
    private readonly Mock<ILogger<BlobStorageService>> _mockLogger;
    private readonly Mock<IConfiguration> _mockConfiguration;

    public BlobStorageServiceTests()
    {
        _mockLogger = new Mock<ILogger<BlobStorageService>>();
        _mockConfiguration = new Mock<IConfiguration>();
    }

    [Fact]
    public void BlobStorageService_ThrowsException_WhenStorageUriNotConfigured()
    {
        _mockConfiguration
            .Setup(c => c[ConfigurationKeys.Azure.StorageAccountUri])
            .Returns((string?)null);

        Assert.Throws<InvalidOperationException>(() =>
            new BlobStorageService(_mockConfiguration.Object, _mockLogger.Object));
    }
}
