using System.Security.Claims;
using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class ShipmentsController
{
    public static void MapShipmentsController(this WebApplication app)
    {
        var group = app.MapGroup("/api/shipments").WithTags("Shipments");

        group.MapPost("/", async (CreateShipmentRequestDto requestDto, IShipmentService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateShipment(requestDto, cancellationToken);

            return Results.Created($"/api/shipments/{result.Id}", result);
        }).RequireAuthorization(Policies.ShopTeam);

        group.MapPut("/{id:guid}/status", async (Guid id, UpdateShipmentStatusRequestDto requestDto, IShipmentService service,
            CancellationToken cancellationToken) =>
        {
            await service.UpdateStatus(id, requestDto, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.ShopTeam);

        // Tracking: same access as the order
        group.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal user, IShipmentService service, IOrderService orderService,
            CancellationToken cancellationToken) =>
        {
            var result = await service.GetShipmentById(id, cancellationToken);

            var order = await orderService.GetOrderById(result.OrderId, cancellationToken);
            user.EnsureCanAccess(order.UserId);

            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapGet("/", async (Guid orderId, ClaimsPrincipal user, IShipmentService service, IOrderService orderService,
            CancellationToken cancellationToken) =>
        {
            var order = await orderService.GetOrderById(orderId, cancellationToken);
            user.EnsureCanAccess(order.UserId);

            var result = await service.GetShipmentsForOrder(orderId, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();
    }
}
