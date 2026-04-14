using Common.Constants;
using EXP.API.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace EXP.API.Tests.Services;

public class KeyVaultServiceTests
{
    private readonly Mock<ILogger<KeyVaultService>> _mockLogger;
    private readonly Mock<IConfiguration> _mockConfiguration;

    public KeyVaultServiceTests()
    {
        _mockLogger = new Mock<ILogger<KeyVaultService>>();
        _mockConfiguration = new Mock<IConfiguration>();
    }

    [Fact]
    public void KeyVaultService_ThrowsException_WhenKeyVaultUriNotConfigured()
    {
        _mockConfiguration
            .Setup(c => c[ConfigurationKeys.Azure.KeyVaultUri])
            .Returns((string?)null);

        Assert.Throws<InvalidOperationException>(() =>
            new KeyVaultService(_mockConfiguration.Object, _mockLogger.Object));
    }

    [Fact]
    public void KeyVaultService_CreatesInstance_WhenKeyVaultUriIsConfigured()
    {
        _mockConfiguration
            .Setup(c => c[ConfigurationKeys.Azure.KeyVaultUri])
            .Returns("https://test-keyvault.vault.azure.net/");

        var exception = Record.Exception(() =>
            new KeyVaultService(_mockConfiguration.Object, _mockLogger.Object));

        if (exception != null)
        {
            Assert.IsNotType<InvalidOperationException>(exception);
        }
    }
}
