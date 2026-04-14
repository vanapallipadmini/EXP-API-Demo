namespace EXP.API.Services;

public interface ISystemApiClient
{
    Task<TResponse?> GetAsync<TResponse>(string endpoint, string jwtToken, CancellationToken cancellationToken = default);
    Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest request, string jwtToken, CancellationToken cancellationToken = default);
}
