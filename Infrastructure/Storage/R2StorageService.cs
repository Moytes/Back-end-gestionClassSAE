using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;

namespace Back_end_clases.Infrastructure.Storage;

/// <summary>
/// Almacenamiento de archivos en Cloudflare R2 (API compatible con S3).
/// </summary>
public class R2StorageService : IR2StorageService, IDisposable
{
    private readonly R2Options _options;
    private readonly Lazy<AmazonS3Client> _client;

    public R2StorageService(IOptions<R2Options> options)
    {
        _options = options.Value;
        _client = new Lazy<AmazonS3Client>(CreateClient);
    }

    public bool IsConfigured =>
        IsRealValue(_options.AccountId) &&
        IsRealValue(_options.AccessKeyId) &&
        IsRealValue(_options.SecretAccessKey) &&
        IsRealValue(_options.Bucket);

    private static bool IsRealValue(string value) =>
        !string.IsNullOrWhiteSpace(value) &&
        !value.StartsWith("REEMPLAZAR", StringComparison.OrdinalIgnoreCase);

    private AmazonS3Client CreateClient()
    {
        if (!IsConfigured)
            throw new InvalidOperationException(
                "Cloudflare R2 no está configurado. Reemplaza los valores de la sección \"R2\" en appsettings.json " +
                "(AccountId, AccessKeyId, SecretAccessKey, Bucket, PublicBaseUrl) con las credenciales de tu bucket.");

        var config = new AmazonS3Config
        {
            ServiceURL = $"https://{_options.AccountId}.r2.cloudflarestorage.com",
            ForcePathStyle = true,
            // R2 no soporta los checksums CRC32 que el SDK v4 calcula por defecto
            RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
            ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
        };

        return new AmazonS3Client(_options.AccessKeyId, _options.SecretAccessKey, config);
    }

    public async Task<R2UploadResult> UploadAsync(Stream content, string fileName, string contentType, string folder, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var key = $"{folder}/{DateTime.UtcNow:yyyy/MM}/{Guid.NewGuid():N}{extension}";

        var request = new PutObjectRequest
        {
            BucketName = _options.Bucket,
            Key = key,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false
        };

        await _client.Value.PutObjectAsync(request, cancellationToken);

        var url = $"{_options.PublicBaseUrl.TrimEnd('/')}/{key}";
        return new R2UploadResult(key, url);
    }

    public async Task DeleteAsync(string key, CancellationToken cancellationToken = default)
    {
        await _client.Value.DeleteObjectAsync(new DeleteObjectRequest
        {
            BucketName = _options.Bucket,
            Key = key
        }, cancellationToken);
    }

    public void Dispose()
    {
        if (_client.IsValueCreated)
            _client.Value.Dispose();
        GC.SuppressFinalize(this);
    }
}
