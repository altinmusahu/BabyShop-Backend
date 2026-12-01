using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class SuppliersController
{
    public static void MapSuppliersController(this WebApplication app)
    {
        var group = app.MapGroup("/api/suppliers").WithTags("Suppliers").RequireAuthorization(Policies.ShopTeam);

        group.MapGet("/", async (ISupplierService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetSuppliers(cancellationToken);

            return Results.Ok(result);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISupplierService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetSupplierById(id, cancellationToken);

            return Results.Ok(result);
        });

        group.MapPost("/", async (CreateSupplierRequestDto requestDto, ISupplierService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateSupplier(requestDto, cancellationToken);

            return Results.Created($"/api/suppliers/{result.Id}", result);
        });

        group.MapPost("/{id:guid}/products", async (Guid id, CreateSupplierProductRequestDto requestDto, ISupplierService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.AddSupplierProduct(id, requestDto, cancellationToken);

            return Results.Created($"/api/suppliers/{id}/products", result);
        });

        group.MapGet("/{id:guid}/products", async (Guid id, ISupplierService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetSupplierProducts(id, cancellationToken);

            return Results.Ok(result);
        });
    }
}
