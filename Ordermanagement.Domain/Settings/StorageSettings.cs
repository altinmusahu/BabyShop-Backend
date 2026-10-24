namespace BabyShop.Domain.Settings;

/// <summary>
/// "Storage" section of appsettings for the S3 compatible bucket. Every value falls back to the AWS_* environment
/// variables that Railway adds when the bucket is connected to the service
/// </summary>
public class StorageSettings
{
    public const string SectionName = "Storage";

    /// <summary>
    /// Bucket endpoint (AWS_ENDPOINT_URL)
    /// </summary>
    public string? ServiceUrl { get; set; }

    /// <summary>
    /// Bucket region (AWS_DEFAULT_REGION)
    /// </summary>
    public string? Region { get; set; }

    /// <summary>
    /// Bucket name (AWS_S3_BUCKET_NAME)
    /// </summary>
    public string? BucketName { get; set; }

    /// <summary>
    /// Access key id (AWS_ACCESS_KEY_ID)
    /// </summary>
    public string? AccessKeyId { get; set; }

    /// <summary>
    /// Secret access key (AWS_SECRET_ACCESS_KEY)
    /// </summary>
    public string? SecretAccessKey { get; set; }

    /// <summary>
    /// Folder inside the bucket that holds every file of this project, so one bucket can be shared by several projects
    /// </summary>
    public string RootPrefix { get; set; } = "babyshop";

    /// <summary>
    /// Use bucket.com/name/key instead of name.bucket.com/key. Only needed for providers that do not support virtual hosted urls
    /// </summary>
    public bool ForcePathStyle { get; set; }

    /// <summary>
    /// How long a signed download url is valid
    /// </summary>
    public int UrlExpiryMinutes { get; set; } = 60;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ServiceUrl) && !string.IsNullOrWhiteSpace(BucketName)
        && !string.IsNullOrWhiteSpace(AccessKeyId) && !string.IsNullOrWhiteSpace(SecretAccessKey);
}
