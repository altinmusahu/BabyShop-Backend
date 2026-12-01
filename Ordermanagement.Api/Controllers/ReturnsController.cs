using System.Security.Claims;
using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Enums;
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

        // Staff only routes need their own group: AllowAnonymous on "group" would win over RequireAuthorization on the endpoint
        var staffGroup = app.MapGroup("/api/returns").WithTags("Returns").RequireAuthorization(Policies.Staff);

        // Admin returns list; mapped before "/{id:guid}" for clarity (the guid constraint already keeps them apart)
        staffGroup.MapGet("/all_returns", async (ClaimsPrincipal user, IReturnService service, CancellationToken cancellationToken,
            ReturnStatus? status = null, string? q = null, int page = 1, int pageSize = 20, Guid? supplierId = null) =>
        {
            var result = await service.GetReturns(status, q, page, pageSize, user.ResolveSupplierScope(supplierId), cancellationToken);

            return Results.Ok(result);
        });

        group.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal user, IReturnService service, IOrderService orderService,
            CancellationToken cancellationToken) =>
        {
            var result = await service.GetReturnById(id, cancellationToken);

            var order = await orderService.GetOrderById(result.OrderId, cancellationToken);
            await user.EnsureCanAccessOrder(result.OrderId, order.UserId, orderService, cancellationToken);

            return Results.Ok(result);
        });

        group.MapGet("/", async (Guid orderId, ClaimsPrincipal user, IReturnService service, IOrderService orderService,
            CancellationToken cancellationToken) =>
        {
            var order = await orderService.GetOrderById(orderId, cancellationToken);
            await user.EnsureCanAccessOrder(orderId, order.UserId, orderService, cancellationToken);

            var result = await service.GetReturnsForOrder(orderId, cancellationToken);

            return Results.Ok(result);
        });

        group.MapPut("/{id:guid}/status", async (Guid id, UpdateReturnStatusRequestDto requestDto, ClaimsPrincipal user, IReturnService service,
            IOrderService orderService, CancellationToken cancellationToken) =>
        {
            // A supplier's account handles the returns of orders holding its products only
            if (user.GetSupplierId() is not null)
            {
                var returnRequest = await service.GetReturnById(id, cancellationToken);
                await user.EnsureCanAccessOrder(returnRequest.OrderId, null, orderService, cancellationToken);
            }

            await service.UpdateStatus(id, requestDto, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.Staff);
    }
}
