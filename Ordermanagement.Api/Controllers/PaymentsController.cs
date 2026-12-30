using System.Security.Claims;
using BabyShop.CommonApi.Authorization;
using BabyShop.CommonApi.Webhooks;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils.Services;
using Microsoft.Extensions.Options;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class PaymentsController
{
    public static void MapPaymentsController(this WebApplication app)
    {
        var group = app.MapGroup("/api/payments").WithTags("Payments");

        // Payments recorded by hand. Customers pay with POST /api/orders/{id}/payment-session
        group.MapPost("/", async (CreatePaymentRequestDto requestDto, IPaymentService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreatePayment(requestDto, cancellationToken);

            return Results.Created($"/api/payments/{result.Id}", result);
        }).RequireAuthorization(Policies.Admin);

        group.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal user, IPaymentService service, IOrderService orderService,
            CancellationToken cancellationToken) =>
        {
            var result = await service.GetPaymentById(id, cancellationToken);

            var order = await orderService.GetOrderById(result.OrderId, cancellationToken);
            user.EnsureCanAccess(order.UserId);

            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapGet("/", async (Guid orderId, IPaymentService service, IOrderService orderService, CancellationToken cancellationToken) =>
        {
            _ = await orderService.GetOrderById(orderId, cancellationToken);

            var result = await service.GetPaymentsForOrder(orderId, cancellationToken);

            return Results.Ok(result);
        }).RequireAuthorization(Policies.Admin);

        group.MapPut("/{id:guid}/status", async (Guid id, UpdatePaymentStatusRequestDto requestDto, IPaymentService service,
            CancellationToken cancellationToken) =>
        {
            await service.UpdateStatus(id, requestDto, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.ShopTeam);

        group.MapPost("/{id:guid}/refunds", async (Guid id, CreateRefundRequestDto requestDto, ClaimsPrincipal user, IPaymentService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.CreateRefund(id, requestDto with { CreatedByUserId = user.GetRequiredUserId() }, cancellationToken);

            return Results.Created($"/api/payments/{id}/refunds", result);
        }).RequireAuthorization(Policies.ShopTeam);

        group.MapGet("/{id:guid}/refunds", async (Guid id, IPaymentService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetRefunds(id, cancellationToken);

            return Results.Ok(result);
        }).RequireAuthorization(Policies.ShopTeam);

        // Payrexx has its own format, so this address does not go to the general one below. Its content is not trusted: it only says
        // which order to ask Payrexx about. A 5xx answer makes Payrexx send it again
        group.MapPost("/webhooks/payrexx", async (HttpRequest request, IPaymentSessionService service, IOptions<PayrexxSettings> settings,
            CancellationToken cancellationToken) =>
        {
            var orderId = await PayrexxWebhook.ReadOrderId(request, settings.Value.WebhookSecret, cancellationToken);

            if (orderId is not null)
                await service.HandleNotification(orderId.Value, cancellationToken);

            return Results.Ok(new { received = true });
        }).AllowAnonymous();

        // Called by the payment provider, not by users. TODO: verify the provider signature before trusting the event
        group.MapPost("/webhooks/{provider}", async (PaymentProvider provider, RecordPaymentWebhookRequestDto requestDto, IPaymentService service,
            CancellationToken cancellationToken) =>
        {
            await service.RecordWebhook(provider, requestDto, cancellationToken);

            return Results.Ok();
        }).AllowAnonymous();
    }
}
