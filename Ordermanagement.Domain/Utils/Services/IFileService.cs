using BabyShop.Domain.Enums;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IFileService
{
    /// <summary>
    /// Validates and uploads a file into a folder under a new unique key
    /// </summary>
    /// <param name="folder">Folder</param>
    /// <param name="content">File content</param>
    /// <param name="fileName">Original file name, only the extension is used</param>
    /// <param name="length">File size in bytes</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns><seealso cref="UploadedFileResponseDto"/>, Url is the relative public url or null for private folders</returns>
    Task<UploadedFileResponseDto> Upload(FileFolder folder, Stream content, string fileName, long length, CancellationToken cancellationToken);

    /// <summary>
    /// Signed download url of a file in a public folder. Files in private folders are reported as not found
    /// </summary>
    /// <param name="key">File key</param>
    Task<string> GetPublicDownloadUrl(string key);

    /// <summary>
    /// Signed download url of any file. The caller is responsible for checking access
    /// </summary>
    /// <param name="key">File key</param>
    Task<string> GetDownloadUrl(string key);

    /// <summary>
    /// How long a signed download url is valid
    /// </summary>
    TimeSpan DownloadUrlLifetime { get; }

    /// <summary>
    /// Deletes a file
    /// </summary>
    /// <param name="key">File key</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    Task Delete(string key, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes the file behind a url this service returned (e.g. a stored LogoUrl). Urls of other sites are ignored.
    /// Never throws: used for cleanup after the database is already saved, a failure is only logged
    /// </summary>
    /// <param name="url">Relative or absolute file url, or null</param>
    Task TryDeleteByUrl(string? url);
}
