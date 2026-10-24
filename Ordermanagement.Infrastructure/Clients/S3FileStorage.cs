using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils.Services;
using Microsoft.Extensions.Options;

namespace BabyShop.Infrastructure.Clients;

/// <summary>
/// File storage on an S3 compatible bucket (Railway bucket). Registered as singleton, the S3 client is thread safe
/// </summary>
public sealed class S3FileStorage : IFileStorage, IDisposable
{
    private readonly AmazonS3Client client;
    private readonly string bucketName;
    private readonly string rootPrefix;

    public S3FileStorage(IOptions<StorageSettings> options)
    {
        var settings = options.Value;

        if (!settings.IsConfigured)
            throw new InvalidOperationException(
                "File storage is not configured. Connect the bucket to the service on Railway (AWS_* variables) or fill the 'Storage' section locally.");

        var config = new AmazonS3Config
        {
            ServiceURL = settings.ServiceUrl,
            AuthenticationRegion = string.IsNullOrWhiteSpace(settings.Region) ? "auto" : settings.Region,
            ForcePathStyle = settings.ForcePathStyle,
            // S3 compatible providers do not support every checksum the AWS SDK sends by default
            RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
            ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
        };

        client = new AmazonS3Client(new BasicAWSCredentials(settings.AccessKeyId, settings.SecretAccessKey), config);
        bucketName = settings.BucketName!;
        rootPrefix = settings.RootPrefix.Trim('/');
    }

    ///<inheritdoc />
    public async Task Upload(string key, Stream content, string contentType, string? cacheControl, CancellationToken cancellationToken)
    {
        var request = new PutObjectRequest
        {
            BucketName = bucketName,
            Key = FullKey(key),
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false,
            UseChunkEncoding = false
        };

        if (cacheControl is not null)
            request.Headers.CacheControl = cacheControl;

        await client.PutObjectAsync(request, cancellationToken);
    }

    ///<inheritdoc />
    public async Task Delete(string key, CancellationToken cancellationToken)
        => await client.DeleteObjectAsync(bucketName, FullKey(key), cancellationToken);

    ///<inheritdoc />
    public Task<string> GetDownloadUrl(string key, TimeSpan expiresIn)
        => client.GetPreSignedURLAsync(new GetPreSignedUrlRequest
        {
            BucketName = bucketName,
            Key = FullKey(key),
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.Add(expiresIn)
        });

    private string FullKey(string key) => string.IsNullOrEmpty(rootPrefix) ? key : $"{rootPrefix}/{key}";

    public void Dispose() => client.Dispose();
}
