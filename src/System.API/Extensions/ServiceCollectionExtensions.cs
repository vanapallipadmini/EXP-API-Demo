using SystemAPI.Services;

namespace SystemAPI.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<IKeyVaultService, KeyVaultService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddHttpClient<IExternalApiClient, ExternalApiClient>();

        return services;
    }
}
