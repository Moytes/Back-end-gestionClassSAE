namespace Back_end_clases.Infrastructure.Storage;

public record R2UploadResult(string Key, string Url);

public interface IR2StorageService
{
    bool IsConfigured { get; }

    Task<R2UploadResult> UploadAsync(Stream content, string fileName, string contentType, string folder, CancellationToken cancellationToken = default);

    Task DeleteAsync(string key, CancellationToken cancellationToken = default);
}
