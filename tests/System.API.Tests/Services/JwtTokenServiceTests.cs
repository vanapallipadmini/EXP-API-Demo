using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using SystemAPI.Services;
using Xunit;

namespace System.API.Tests.Services;

public class JwtTokenServiceTests
{
    private readonly Mock<IKeyVaultService> _mockKeyVaultService;
    private readonly Mock<ILogger<JwtTokenService>> _mockLogger;
    private readonly Mock<IConfiguration> _mockConfiguration;

    public JwtTokenServiceTests()
    {
        _mockKeyVaultService = new Mock<IKeyVaultService>();
        _mockLogger = new Mock<ILogger<JwtTokenService>>();
        _mockConfiguration = new Mock<IConfiguration>();
    }

    [Fact]
    public void JwtTokenService_ThrowsException_WhenTenantIdNotConfigured()
    {
        _mockConfiguration
            .Setup(c => c["SystemApi:ServicePrincipal:TenantId"])
            .Returns((string?)null);

        Assert.Throws<InvalidOperationException>(() =>
            new JwtTokenService(_mockConfiguration.Object, _mockKeyVaultService.Object, _mockLogger.Object));
    }

    [Fact]
    public void JwtTokenService_ThrowsException_WhenClientIdNotConfigured()
    {
        _mockConfiguration
            .Setup(c => c["SystemApi:ServicePrincipal:TenantId"])
            .Returns("test-tenant-id");
        _mockConfiguration
            .Setup(c => c["SystemApi:ServicePrincipal:ClientId"])
            .Returns((string?)null);

        Assert.Throws<InvalidOperationException>(() =>
            new JwtTokenService(_mockConfiguration.Object, _mockKeyVaultService.Object, _mockLogger.Object));
    }
}
