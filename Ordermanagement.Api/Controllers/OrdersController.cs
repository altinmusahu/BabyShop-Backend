using System.Security.Claims;
using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class OrdersController
{
    public static void MapOrdersController(this WebApplication app)
    {
        var group = app.MapGroup("/api/orders").WithTags("Orders");

        // Checkout works for guests (guest cart) and members (their own cart)
        group.MapPost("/", async (PlaceOrderRequestDto requestDto, ClaimsPrincipal user, IOrderService service, ICartService cartService,
            CancellationToken cancellationToken) =>
        {
            user.EnsureCanAccess(await cartService.GetCartOwnerId(requestDto.CartId, cancellationToken));

            var result = await service.PlaceOrder(requestDto, cancellationToken);

            return Results.Created($"/api/orders/{result.Id}", result);
        }).AllowAnonymous();

        // Guest orders can be opened with their id (order confirmation page); member orders only by the member or staff
        group.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal user, IOrderService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetOrderById(id, cancellationToken);

            user.EnsureCanAccess(result.UserId);

            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapGet("/get-number-order", async (IOrderService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetNumberOfOrders(cancellationToken);

            return Results.Ok(result);

        }).AllowAnonymous();

        group.MapGet("/all_orders", async (Guid? userId, OrderStatus? status, DateTime? startTime, DateTime? endTime, IOrderService service, CancellationToken cancellationToken,
            int page = 1, int pageSize = 20) =>
        {
            var result = await service.GetOrders(userId, status, startTime, endTime, page, pageSize, cancellationToken);

            return Results.Ok(result);
        });

        group.MapGet("/get-total-by-day", 
            async (DateTime day ,IOrderService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetGrandTotalByDay(day, cancellationToken);

            return Results.Ok(result);
        });

        group.MapPut("/{id:guid}/status", async (Guid id, ChangeOrderStatusRequestDto requestDto, ClaimsPrincipal user, IOrderService service,
            CancellationToken cancellationToken) =>
        {
            await service.ChangeStatus(id, requestDto with { ChangedByUserId = user.GetRequiredUserId() }, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.Staff);

        group.MapGet("/{id:guid}/history", async (Guid id, ClaimsPrincipal user, IOrderService service, CancellationToken cancellationToken) =>
        {
            var order = await service.GetOrderById(id, cancellationToken);
            user.EnsureCanAccess(order.UserId);

            var result = await service.GetStatusHistory(id, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();
    }
}
