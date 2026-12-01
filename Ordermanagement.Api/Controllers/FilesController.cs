using BabyShop.CommonApi.Authorization;
using BabyShop.CommonApi.Extensions;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Services;

namespace BabyShop.Api.Controllers;

public static class FilesController
{
    public static void MapFilesController(this WebApplication app)
    {
        var group = app.MapGroup("/api/files").WithTags("Files");

        // Upload: returns the Url to save as FileUrl/LogoUrl (public folders) and the Key (all folders)
        group.MapPost("/", async (FileFolder folder, IFormFile file, HttpRequest request, IFileService service, CancellationToken cancellationToken) =>
        {
            await using var content = file.OpenReadStream();

            var result = await service.Upload(folder, content, file.FileName, file.Length, cancellationToken);

            return Results.Ok(result with { Url = request.ToAbsoluteUrl(result.Url) });
        }).RequireAuthorization(Policies.Staff)
          .DisableAntiforgery();

        // Signed url of any file, e.g. to review a user document
        group.MapGet("/signed-url", async (string key, IFileService service) =>
        {
            var url = await service.GetDownloadUrl(key);

            return Results.Ok(new { Url = url, ExpiresIn = service.DownloadUrlLifetime });
        }).RequireAuthorization(Policies.Staff);

        // Permanent link of a public file: redirects to a short lived signed url of the private bucket
        group.MapGet("/{**key}", async (string key, HttpContext context, IFileService service) =>
        {
            var url = await service.GetPublicDownloadUrl(key);

            // Cache the redirect a bit shorter than the signed url lives
            var maxAge = Math.Max(0, (int)service.DownloadUrlLifetime.TotalSeconds - 300);
            context.Response.Headers.CacheControl = $"public, max-age={maxAge}";

            return Results.Redirect(url);
        }).AllowAnonymous();

        // Deleting any stored file (logos, other suppliers' images) is for the shop team only
        group.MapDelete("/", async (string key, IFileService service, CancellationToken cancellationToken) =>
        {
            await service.Delete(key, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.ShopTeam);
    }
}
