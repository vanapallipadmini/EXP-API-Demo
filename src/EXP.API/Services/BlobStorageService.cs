using Azure.Identity;
using Azure.Storage.Blobs;
using Common.Constants;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;

namespace EXP.API.Services;

public class BlobStorageService : IBlobStorageService
{
    private readonly BlobContainerClient _containerClient;
    private readonly ILogger<BlobStorageService> _logger;

    public BlobStorageService(IConfiguration configuration, ILogger<BlobStorageService> logger)
    {
        _logger = logger;

        var storageUri = configuration[ConfigurationKeys.Azure.StorageAccountUri]
            ?? throw new InvalidOperationException("Storage account URI is not configured.");

        var containerName = configuration[ConfigurationKeys.Azure.BlobContainerName] ?? "expapi-data";

        var credential = new DefaultAzureCredential();
        var blobServiceClient = new BlobServiceClient(new Uri(storageUri), credential);
        _containerClient = blobServiceClient.GetBlobContainerClient(containerName);
    }

    public async Task<string?> DownloadBlobAsync(string blobName, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Downloading blob {BlobName}", blobName);
            var blobClient = _containerClient.GetBlobClient(blobName);

            if (!await blobClient.ExistsAsync(cancellationToken))
            {
                _logger.LogWarning("Blob {BlobName} does not exist", blobName);
                return null;
            }

            var response = await blobClient.DownloadContentAsync(cancellationToken);
            return response.Value.Content.ToString();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to download blob {BlobName}", blobName);
            throw new InvalidOperationException($"{ErrorMessages.BlobStorageError} Blob: {blobName}", ex);
        }
    }

    public async Task UploadBlobAsync(string blobName, string content, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Uploading blob {BlobName}", blobName);
            await _containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

            var blobClient = _containerClient.GetBlobClient(blobName);
            var bytes = Encoding.UTF8.GetBytes(content);
            using var stream = new MemoryStream(bytes);
            await blobClient.UploadAsync(stream, overwrite: true, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upload blob {BlobName}", blobName);
            throw new InvalidOperationException($"{ErrorMessages.BlobStorageError} Blob: {blobName}", ex);
        }
    }

    public async Task<bool> BlobExistsAsync(string blobName, CancellationToken cancellationToken = default)
    {
        var blobClient = _containerClient.GetBlobClient(blobName);
        var response = await blobClient.ExistsAsync(cancellationToken);
        return response.Value;
    }

    public async Task DeleteBlobAsync(string blobName, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting blob {BlobName}", blobName);
            var blobClient = _containerClient.GetBlobClient(blobName);
            await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete blob {BlobName}", blobName);
            throw new InvalidOperationException($"{ErrorMessages.BlobStorageError} Blob: {blobName}", ex);
        }
    }
}
