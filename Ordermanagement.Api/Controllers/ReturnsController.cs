using System.Security.Claims;
using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class ReturnsController
{
    public static void MapReturnsController(this WebApplication app)
    {
        // Same access as the order: guest orders by id, member orders by the member or staff
        var group = app.MapGroup("/api/returns").WithTags("Returns").AllowAnonymous();

        group.MapPost("/", async (CreateReturnRequestDto requestDto, ClaimsPrincipal user, IReturnService service, IOrderService orderService,
            CancellationToken cancellationToken) =>
        {
            var order = await orderService.GetOrderById(requestDto.OrderId, cancellationToken);
            user.EnsureCanAccess(order.UserId);

            var result = await service.CreateReturn(requestDto, cancellationToken);

            return Results.Created($"/api/returns/{result.Id}", result);
        });

        group.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal user, IReturnService service, IOrderService orderService,
            CancellationToken cancellationToken) =>
        {
            var result = await service.GetReturnById(id, cancellationToken);

            var order = await orderService.GetOrderById(result.OrderId, cancellationToken);
            user.EnsureCanAccess(order.UserId);

            return Results.Ok(result);
        });

        group.MapGet("/", async (Guid orderId, ClaimsPrincipal user, IReturnService service, IOrderService orderService,
            CancellationToken cancellationToken) =>
        {
            var order = await orderService.GetOrderById(orderId, cancellationToken);
            user.EnsureCanAccess(order.UserId);

            var result = await service.GetReturnsForOrder(orderId, cancellationToken);

            return Results.Ok(result);
        });

        group.MapPut("/{id:guid}/status", async (Guid id, UpdateReturnStatusRequestDto requestDto, IReturnService service,
            CancellationToken cancellationToken) =>
        {
            await service.UpdateStatus(id, requestDto, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.Staff);
    }
}
