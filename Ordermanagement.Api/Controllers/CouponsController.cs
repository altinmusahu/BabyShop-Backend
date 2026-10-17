using System.Security.Claims;
using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class CouponsController
{
    public static void MapCouponsController(this WebApplication app)
    {
        var group = app.MapGroup("/api/coupons").WithTags("Coupons");

        group.MapGet("/", async (ICouponService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetCoupons(cancellationToken);

            return Results.Ok(result);
        }).RequireAuthorization(Policies.Staff);

        group.MapPost("/", async (CreateCouponRequestDto requestDto, ICouponService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateCoupon(requestDto, cancellationToken);

            return Results.Created("/api/coupons", result);
        }).RequireAuthorization(Policies.Staff);

        // Used in the cart by guests and members; a member is always checked as themselves
        group.MapPost("/validate", async (ValidateCouponRequestDto requestDto, ClaimsPrincipal user, ICouponService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.ValidateCoupon(requestDto with { UserId = user.GetUserId() }, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();
    }
}
