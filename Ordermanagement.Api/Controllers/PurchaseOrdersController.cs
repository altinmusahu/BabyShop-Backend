using System.Security.Claims;
using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class PurchaseOrdersController
{
    public static void MapPurchaseOrdersController(this WebApplication app)
    {
        var group = app.MapGroup("/api/purchase-orders").WithTags("Purchase Orders").RequireAuthorization(Policies.ShopTeam);

        group.MapGet("/", async (Guid? supplierId, PurchaseOrderStatus? status, IPurchaseOrderService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetPurchaseOrders(supplierId, status, cancellationToken);

            return Results.Ok(result);
        });

        group.MapGet("/{id:guid}", async (Guid id, IPurchaseOrderService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetPurchaseOrderById(id, cancellationToken);

            return Results.Ok(result);
        });

        group.MapPost("/", async (CreatePurchaseOrderRequestDto requestDto, ClaimsPrincipal user, IPurchaseOrderService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.CreatePurchaseOrder(requestDto with { CreatedByUserId = user.GetRequiredUserId() }, cancellationToken);

            return Results.Created($"/api/purchase-orders/{result.Id}", result);
        });

        group.MapPost("/{id:guid}/ordered", async (Guid id, IPurchaseOrderService service, CancellationToken cancellationToken) =>
        {
            await service.MarkOrdered(id, cancellationToken);

            return Results.NoContent();
        });

        group.MapPost("/{id:guid}/receive", async (Guid id, ClaimsPrincipal user, IPurchaseOrderService service, CancellationToken cancellationToken) =>
        {
            await service.Receive(id, user.GetRequiredUserId(), cancellationToken);

            return Results.NoContent();
        });
    }
}
