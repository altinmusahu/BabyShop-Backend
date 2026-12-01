using BabyShop.CommonApi.Authorization;
using BabyShop.CommonApi.Extensions;
using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

public static class BrandsController
{
    public static void MapBrandsController(this WebApplication app)
    {
        var group = app.MapGroup("/api/brands").WithTags("Brands");

        group.MapGet("/", async (HttpRequest request, IBrandService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetBrands(cancellationToken);

            return Results.Ok(result.Select(b => WithAbsoluteLogoUrl(b, request)));
        }).AllowAnonymous();

        group.MapGet("/{id:guid}", async (Guid id, HttpRequest request, IBrandService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetBrandById(id, cancellationToken);

            return Results.Ok(WithAbsoluteLogoUrl(result, request));
        }).AllowAnonymous();

        // multipart/form-data: Name, Slug and an optional Logo image
        group.MapPost("/", async ([FromForm] CreateBrandRequestDto requestDto, IFormFile? logo, HttpRequest request,
            IBrandService service, CancellationToken cancellationToken) =>
        {
            await using var logoContent = logo?.OpenReadStream();

            var result = await service.CreateBrand(requestDto,
                logo is null ? null : new FileUploadRequestDto(logoContent!, logo.FileName, logo.Length), cancellationToken);

            return Results.Created($"/api/brands/{result.Id}", WithAbsoluteLogoUrl(result, request));
        }).RequireAuthorization(Policies.ShopTeam)
          .DisableAntiforgery();

        // multipart/form-data: Name, Slug, IsActive, RemoveLogo and an optional new Logo image
        group.MapPut("/{id:guid}", async (Guid id, [FromForm] UpdateBrandRequestDto requestDto, IFormFile? logo, HttpRequest request,
            IBrandService service, CancellationToken cancellationToken) =>
        {
            await using var logoContent = logo?.OpenReadStream();

            var result = await service.UpdateBrand(id, requestDto,
                logo is null ? null : new FileUploadRequestDto(logoContent!, logo.FileName, logo.Length), cancellationToken);

            return Results.Ok(WithAbsoluteLogoUrl(result, request));
        }).RequireAuthorization(Policies.ShopTeam)
          .DisableAntiforgery();

        group.MapDelete("/{id:guid}", async (Guid id, IBrandService service, CancellationToken cancellationToken) =>
        {
            await service.DeleteBrand(id, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.ShopTeam);
    }

    private static BrandResponseDto WithAbsoluteLogoUrl(BrandResponseDto brand, HttpRequest request)
        => brand with { LogoUrl = request.ToAbsoluteUrl(brand.LogoUrl) };
}
