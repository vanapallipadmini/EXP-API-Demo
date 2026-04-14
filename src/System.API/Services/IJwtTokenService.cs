using SystemAPI.Models;

namespace SystemAPI.Services;

public interface IJwtTokenService
{
    Task<JwtTokenResponse> GetTokenAsync(string scope, CancellationToken cancellationToken = default);
}
