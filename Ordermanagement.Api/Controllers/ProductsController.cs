using BabyShop.CommonApi.Authorization;
using BabyShop.CommonApi.Extensions;
using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

public static class ProductsController
{
    public static void MapProductsController(this WebApplication app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", async (string language, Guid? categoryId, HttpRequest request, IProductService service, CancellationToken cancellationToken,
            int page = 1, int pageSize = 20) =>
        {
            var result = await service.GetProducts(language, categoryId, page, pageSize, cancellationToken);

            return Results.Ok(result with
            {
                Items = result.Items.Select(p => p with { PrimaryImageUrl = request.ToAbsoluteUrl(p.PrimaryImageUrl) }).ToList()
            });
        }).AllowAnonymous();

        group.MapGet("/{id:guid}", async (Guid id, string language, HttpRequest request, IProductService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetProductById(id, language, cancellationToken);

            return Results.Ok(result with { Images = result.Images.Select(i => WithAbsoluteFileUrl(i, request)).ToList() });
        }).AllowAnonymous();

        group.MapPost("/", async (CreateProductRequestDto requestDto, IProductService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateProduct(requestDto, cancellationToken);

            return Results.Created($"/api/products/{result.Id}", result);
        }).RequireAuthorization(Policies.Staff);

        group.MapPut("/{id:guid}", async (Guid id, UpdateProductRequestDto requestDto, IProductService service, CancellationToken cancellationToken) =>
        {
            await service.UpdateProduct(id, requestDto, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.Staff)
          .Produces(StatusCodes.Status204NoContent);

        group.MapPut("/{id:guid}/translations/{language}", async (Guid id, string language, UpsertProductTranslationRequestDto requestDto,
            IProductService service, CancellationToken cancellationToken) =>
        {
            await service.UpsertTranslation(id, language, requestDto, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.Staff)
          .Produces(StatusCodes.Status204NoContent);

        group.MapPost("/{id:guid}/variants", async (Guid id, CreateProductVariantRequestDto requestDto, IProductService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.AddVariant(id, requestDto, cancellationToken);

            return Results.Created($"/api/variants/{result.Id}/stock", result);
        }).RequireAuthorization(Policies.Staff);

        // multipart/form-data: ProductVariantId, IsPrimary and the Image file
        group.MapPost("/{id:guid}/images", async (Guid id, [FromForm] CreateProductImageRequestDto requestDto, IFormFile? image,
            HttpRequest request, IProductService service, CancellationToken cancellationToken) =>
        {
            await using var imageContent = image?.OpenReadStream();

            var result = await service.AddImage(id, requestDto,
                image is null ? null : new FileUploadRequestDto(imageContent!, image.FileName, image.Length), cancellationToken);

            return Results.Created($"/api/products/{id}", WithAbsoluteFileUrl(result, request));
        }).RequireAuthorization(Policies.Staff)
          .DisableAntiforgery()
          .Produces<ProductImageResponseDto>(StatusCodes.Status201Created);
    }

    private static ProductImageResponseDto WithAbsoluteFileUrl(ProductImageResponseDto image, HttpRequest request)
        => image with { FileUrl = request.ToAbsoluteUrl(image.FileUrl)! };
}
