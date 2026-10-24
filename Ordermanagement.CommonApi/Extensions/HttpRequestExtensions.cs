using Microsoft.AspNetCore.Http;

namespace BabyShop.CommonApi.Extensions;

public static class HttpRequestExtensions
{
    /// <summary>
    /// Turns a url stored relative to this API (e.g. "/api/files/brand-logos/...") into an absolute url.
    /// Absolute urls and null are returned unchanged
    /// </summary>
    public static string? ToAbsoluteUrl(this HttpRequest request, string? url)
        => url is not null && url.StartsWith('/')
            ? $"{request.Scheme}://{request.Host}{request.PathBase}{url}"
            : url;
}
