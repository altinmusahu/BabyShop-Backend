using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class ProductsController
{
    public static void MapProductsController(this WebApplication app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", async (string language, Guid? categoryId, IProductService service, CancellationToken cancellationToken,
            int page = 1, int pageSize = 20) =>
        {
            var result = await service.GetProducts(language, categoryId, page, pageSize, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapGet("/{id:guid}", async (Guid id, string language, IProductService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetProductById(id, language, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapPost("/", async (CreateProductRequestDto requestDto, IProductService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateProduct(requestDto, cancellationToken);

            return Results.Created($"/api/products/{result.Id}", result);
        }).RequireAuthorization(Policies.Staff);

        group.MapPost("/{id:guid}/variants", async (Guid id, CreateProductVariantRequestDto requestDto, IProductService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.AddVariant(id, requestDto, cancellationToken);

            return Results.Created($"/api/variants/{result.Id}/stock", result);
        }).RequireAuthorization(Policies.Staff);

        group.MapPost("/{id:guid}/images", async (Guid id, CreateProductImageRequestDto requestDto, IProductService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.AddImage(id, requestDto, cancellationToken);

            return Results.Created($"/api/products/{id}", result);
        }).RequireAuthorization(Policies.Staff);
    }
}
