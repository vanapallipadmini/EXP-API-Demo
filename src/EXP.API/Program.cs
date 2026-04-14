using Azure.Identity;
using EXP.API.Middleware;
using EXP.API.Services;
using Microsoft.ApplicationInsights.WorkerService;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication(builder =>
    {
        builder.UseMiddleware<ClientCredentialsAuthMiddleware>();
    })
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
        config.AddEnvironmentVariables();

        var builtConfig = config.Build();
        var keyVaultUri = builtConfig["AZURE_KEYVAULT_URI"];

        if (!string.IsNullOrEmpty(keyVaultUri))
        {
            var credential = new DefaultAzureCredential();
            config.AddAzureKeyVault(new Uri(keyVaultUri), credential);
        }
    })
    .ConfigureServices((context, services) =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();

        services.AddHttpClient();

        services.AddSingleton<IKeyVaultService, KeyVaultService>();
        services.AddSingleton<IBlobStorageService, BlobStorageService>();
        services.AddHttpClient<ISystemApiClient, SystemApiClient>();

        services.AddLogging(logging =>
        {
            logging.AddApplicationInsights();
            logging.SetMinimumLevel(LogLevel.Information);
        });
    })
    .Build();

host.Run();
