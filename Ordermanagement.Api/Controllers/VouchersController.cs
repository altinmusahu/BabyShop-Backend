using System.Security.Claims;
using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class VouchersController
{
    public static void MapVouchersController(this WebApplication app)
    {
        var group = app.MapGroup("/api/vouchers").WithTags("Vouchers");

        group.MapPost("/", async (IssueVoucherRequestDto requestDto, ClaimsPrincipal user, IVoucherService service, CancellationToken cancellationToken) =>
        {
            var result = await service.IssueVoucher(requestDto with { CreatedByUserId = user.GetRequiredUserId() }, cancellationToken);

            return Results.Created($"/api/vouchers/{result.Code}", result);
        }).RequireAuthorization(Policies.ShopTeam);

        // Whoever has the code (e.g. a gift card) can check its balance
        group.MapGet("/{code}", async (string code, IVoucherService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetVoucherByCode(code, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();

        // Without userId: the vouchers of the logged in user
        group.MapGet("/", async (Guid? userId, ClaimsPrincipal user, IVoucherService service, CancellationToken cancellationToken) =>
        {
            var ownerUserId = userId ?? user.GetRequiredUserId();
            user.EnsureOwnerOrStaff(ownerUserId);

            var result = await service.GetVouchersForUser(ownerUserId, cancellationToken);

            return Results.Ok(result);
        });

        group.MapGet("/{code}/transactions", async (string code, ClaimsPrincipal user, IVoucherService service, CancellationToken cancellationToken) =>
        {
            var voucher = await service.GetVoucherByCode(code, cancellationToken);
            user.EnsureOwnerOrStaff(voucher.OwnerUserId);

            var result = await service.GetTransactions(code, cancellationToken);

            return Results.Ok(result);
        });

        // The code is the secret; the caller must be allowed to pay the order
        group.MapPost("/{code}/redeem", async (string code, RedeemVoucherRequestDto requestDto, ClaimsPrincipal user, IVoucherService service,
            IOrderService orderService, CancellationToken cancellationToken) =>
        {
            var order = await orderService.GetOrderById(requestDto.OrderId, cancellationToken);
            user.EnsureCanAccess(order.UserId);

            var result = await service.RedeemVoucher(code, requestDto, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapPost("/campaigns", async (CreateVoucherCampaignRequestDto requestDto, IVoucherService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateCampaign(requestDto, cancellationToken);

            return Results.Created("/api/vouchers/campaigns", result);
        }).RequireAuthorization(Policies.ShopTeam);

        group.MapGet("/campaigns", async (IVoucherService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetCampaigns(cancellationToken);

            return Results.Ok(result);
        }).RequireAuthorization(Policies.ShopTeam);

        group.MapPost("/campaigns/claim", async (ClaimVoucherCampaignRequestDto requestDto, ClaimsPrincipal user, IVoucherService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.ClaimCampaign(requestDto with { UserId = user.GetRequiredUserId() }, cancellationToken);

            return Results.Created($"/api/vouchers/{result.Code}", result);
        });
    }
}
