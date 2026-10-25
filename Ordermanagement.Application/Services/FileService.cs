using System.Text.RegularExpressions;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public partial class FileService(IFileStorage storage, IOptions<StorageSettings> options, ILogger<FileService> logger) : IFileService
{
    private const long MegaByte = 1024 * 1024;
    private const string PublicUrlPrefix = "/api/files/";

    // Keys are unique, so a file never changes and browsers can cache it forever
    private const string PublicCacheControl = "public, max-age=31536000, immutable";

    private record FileType(string ContentType, Func<byte[], bool> HasSignature);

    private record FolderRules(string Path, bool IsPublic, long MaxSizeBytes, string[] Extensions);

    private static readonly Dictionary<string, FileType> FileTypes = new()
    {
        [".jpg"] = new("image/jpeg", IsJpeg),
        [".jpeg"] = new("image/jpeg", IsJpeg),
        [".png"] = new("image/png", b => StartsWith(b, 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A)),
        [".webp"] = new("image/webp", b => StartsWith(b, "RIFF"u8) && b.Length >= 12 && b.AsSpan(8, 4).SequenceEqual("WEBP"u8)),
        [".gif"] = new("image/gif", b => StartsWith(b, "GIF8"u8)),
        [".pdf"] = new("application/pdf", b => StartsWith(b, "%PDF"u8))
    };

    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];

    private static readonly Dictionary<FileFolder, FolderRules> Folders = new()
    {
        [FileFolder.ProductImages] = new("product-images", true, 5 * MegaByte, ImageExtensions),
        [FileFolder.CategoryImages] = new("category-images", true, 5 * MegaByte, ImageExtensions),
        [FileFolder.BrandLogos] = new("brand-logos", true, 2 * MegaByte, ImageExtensions),
        [FileFolder.UserDocuments] = new("user-documents", false, 10 * MegaByte, [".pdf", ".jpg", ".jpeg", ".png"])
    };

    ///<inheritdoc />
    public TimeSpan DownloadUrlLifetime => TimeSpan.FromMinutes(options.Value.UrlExpiryMinutes);

    ///<inheritdoc />
    public async Task<UploadedFileResponseDto> Upload(FileFolder folder, Stream content, string fileName, long length, CancellationToken cancellationToken)
    {
        var rules = Folders[folder];
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        if (length <= 0)
            throw new BusinessRuleException("The file is empty.");

        if (length > rules.MaxSizeBytes)
            throw new BusinessRuleException($"The file is too large. The maximum size is {rules.MaxSizeBytes / MegaByte} MB.");

        if (!rules.Extensions.Contains(extension))
            throw new BusinessRuleException($"Only {string.Join(", ", rules.Extensions)} files are allowed.");

        var fileType = FileTypes[extension];

        // The content type and extension come from the client, so check the file really is what it claims to be
        if (!fileType.HasSignature(await ReadHeader(content, cancellationToken)))
            throw new BusinessRuleException($"The file content is not a valid {extension} file.");

        var key = $"{rules.Path}/{DateTime.UtcNow:yyyy}/{DateTime.UtcNow:MM}/{Guid.NewGuid():N}{extension}";

        await storage.Upload(key, content, fileType.ContentType, rules.IsPublic ? PublicCacheControl : "private, no-store", cancellationToken);

        return new UploadedFileResponseDto(key, rules.IsPublic ? PublicUrlPrefix + key : null, fileType.ContentType, length);
    }

    ///<inheritdoc />
    public Task<string> GetPublicDownloadUrl(string key)
    {
        if (!IsValidKey(key) || !Folders.Values.Any(f => f.IsPublic && key.StartsWith(f.Path + "/")))
            throw new NotFoundException("File", key);

        return storage.GetDownloadUrl(key, DownloadUrlLifetime);
    }

    ///<inheritdoc />
    public Task<string> GetDownloadUrl(string key)
    {
        if (!IsValidKey(key))
            throw new NotFoundException("File", key);

        return storage.GetDownloadUrl(key, DownloadUrlLifetime);
    }

    ///<inheritdoc />
    public Task Delete(string key, CancellationToken cancellationToken)
    {
        if (!IsValidKey(key))
            throw new NotFoundException("File", key);

        return storage.Delete(key, cancellationToken);
    }

    ///<inheritdoc />
    public async Task TryDeleteByUrl(string? url)
    {
        var key = KeyFromUrl(url);

        if (key is null)
            return;

        try
        {
            await storage.Delete(key, CancellationToken.None);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Could not delete file {Key} from storage", key);
        }
    }

    /// <summary>
    /// Key of a url like "/api/files/{key}" or "https://host/api/files/{key}", or null when the url is not one of our files
    /// </summary>
    private static string? KeyFromUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return null;

        var path = url.StartsWith('/') ? url : Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri.AbsolutePath : null;

        if (path is null || !path.StartsWith(PublicUrlPrefix, StringComparison.Ordinal))
            return null;

        var key = path[PublicUrlPrefix.Length..];

        return IsValidKey(key) ? key : null;
    }

    /// <summary>
    /// Only keys this service generated are accepted, so a request can never reach other files in the bucket
    /// </summary>
    private static bool IsValidKey(string key) => KeyPattern().IsMatch(key);

    [GeneratedRegex(@"^[a-z-]+/\d{4}/\d{2}/[0-9a-f]{32}\.[a-z0-9]+$")]
    private static partial Regex KeyPattern();

    private static async Task<byte[]> ReadHeader(Stream content, CancellationToken cancellationToken)
    {
        var header = new byte[12];
        var read = await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, cancellationToken);
        content.Position = 0;

        return header[..read];
    }

    private static bool IsJpeg(byte[] bytes) => StartsWith(bytes, 0xFF, 0xD8, 0xFF);

    private static bool StartsWith(byte[] bytes, params byte[] signature) => bytes.AsSpan().StartsWith(signature);

    private static bool StartsWith(byte[] bytes, ReadOnlySpan<byte> signature) => bytes.AsSpan().StartsWith(signature);
}
