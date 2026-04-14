namespace EXP.API.Services;

public interface IBlobStorageService
{
    Task<string?> DownloadBlobAsync(string blobName, CancellationToken cancellationToken = default);
    Task UploadBlobAsync(string blobName, string content, CancellationToken cancellationToken = default);
    Task<bool> BlobExistsAsync(string blobName, CancellationToken cancellationToken = default);
    Task DeleteBlobAsync(string blobName, CancellationToken cancellationToken = default);
}
