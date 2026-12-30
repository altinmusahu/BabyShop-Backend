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

            await user.EnsureCanAccessOrder(id, result.UserId, service, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapGet("/get-number-order", async (Guid? supplierId, ClaimsPrincipal user, IOrderService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetNumberOfOrders(user.ResolveSupplierScope(supplierId), cancellationToken);

            return Results.Ok(result);

        }).RequireAuthorization(Policies.Staff);

        group.MapGet("/all_orders", async (Guid? userId, OrderStatus? status, DateTime? startTime, DateTime? endTime, ClaimsPrincipal user,
            IOrderService service, CancellationToken cancellationToken, int page = 1, int pageSize = 20, Guid? supplierId = null) =>
        {
            var result = await service.GetOrders(userId, status, startTime, endTime, page, pageSize, user.ResolveSupplierScope(supplierId),
                cancellationToken);

            return Results.Ok(result);
        }).RequireAuthorization(Policies.Staff);

        group.MapGet("/get-total-by-day", 
            async (DateTime day, Guid? supplierId, ClaimsPrincipal user, IOrderService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetGrandTotalByDay(day, user.ResolveSupplierScope(supplierId), cancellationToken);

            return Results.Ok(result);
        }).RequireAuthorization(Policies.Staff);

        group.MapPut("/{id:guid}/status", async (Guid id, ChangeOrderStatusRequestDto requestDto, ClaimsPrincipal user, IOrderService service,
            CancellationToken cancellationToken) =>
        {
            // A supplier's account moves only the orders holding its products
            if (user.GetSupplierId() is not null)
                await user.EnsureCanAccessOrder(id, null, service, cancellationToken);

            await service.ChangeStatus(id, requestDto with { ChangedByUserId = user.GetRequiredUserId() }, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.Staff);

        group.MapGet("/{id:guid}/history", async (Guid id, ClaimsPrincipal user, IOrderService service, CancellationToken cancellationToken) =>
        {
            var order = await service.GetOrderById(id, cancellationToken);
            await user.EnsureCanAccessOrder(id, order.UserId, service, cancellationToken);

            var result = await service.GetStatusHistory(id, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();

        // Opens the payment page. The storefront sends the customer to the returned url
        group.MapPost("/{id:guid}/payment-session", async (Guid id, StartPaymentSessionRequestDto requestDto, ClaimsPrincipal user,
            HttpResponse response, IOrderService service, IPaymentSessionService paymentService, CancellationToken cancellationToken) =>
        {
            var order = await service.GetOrderById(id, cancellationToken);
            user.EnsureCanPay(order.UserId);

            var result = await paymentService.StartSession(id, requestDto, cancellationToken);
            response.Headers.CacheControl = "no-store";

            return Results.Ok(result);
        }).AllowAnonymous();

        // The confirmation page asks this every few seconds until the order is paid
        group.MapGet("/{id:guid}/payment-session", async (Guid id, ClaimsPrincipal user, HttpResponse response, IOrderService service,
            IPaymentSessionService paymentService, CancellationToken cancellationToken) =>
        {
            var order = await service.GetOrderById(id, cancellationToken);
            user.EnsureCanPay(order.UserId);

            var result = await paymentService.GetStatus(id, cancellationToken);
            response.Headers.CacheControl = "no-store";

            return Results.Ok(result);
        }).AllowAnonymous();

        // The invoice and the thank-you of a paid order: whether they were sent
        group.MapGet("/{id:guid}/emails", async (Guid id, IOrderEmailService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetEmails(id, cancellationToken);

            return Results.Ok(result);
        }).RequireAuthorization(Policies.Admin);

        // Sends both to the customer again
        group.MapPost("/{id:guid}/emails", async (Guid id, IOrderEmailService service, CancellationToken cancellationToken) =>
        {
            var result = await service.SendAgain(id, cancellationToken);

            return Results.Accepted($"/api/orders/{id}/emails", result);
        }).RequireAuthorization(Policies.Admin);

        // After the e-mail setup was fixed (key, domain): everything that was refused until then, stock alerts too
        group.MapPost("/emails/retry-failed", async (IOrderEmailService service, IStockAlertService stockAlertService,
            CancellationToken cancellationToken) =>
        {
            var count = await service.RetryFailed(cancellationToken) + await stockAlertService.RetryFailed(cancellationToken);

            return Results.Ok(new { count });
        }).RequireAuthorization(Policies.Admin);
    }
}
