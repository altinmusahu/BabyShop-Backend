namespace BabyShop.Domain.Utils.Services;

/// <summary>
/// Low level access to the file bucket. Keys are relative to the project folder (Storage:RootPrefix)
/// </summary>
public interface IFileStorage
{
    /// <summary>
    /// Uploads a file, replacing any file with the same key
    /// </summary>
    /// <param name="key">Path of the file in the bucket</param>
    /// <param name="content">File content</param>
    /// <param name="contentType">Content type the file is served with</param>
    /// <param name="cacheControl">Cache-Control header the file is served with</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    Task Upload(string key, Stream content, string contentType, string? cacheControl, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a file. Deleting a file that does not exist is not an error
    /// </summary>
    /// <param name="key">Path of the file in the bucket</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    Task Delete(string key, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a temporary url that downloads the file directly from the bucket
    /// </summary>
    /// <param name="key">Path of the file in the bucket</param>
    /// <param name="expiresIn">How long the url is valid</param>
    Task<string> GetDownloadUrl(string key, TimeSpan expiresIn);
}
