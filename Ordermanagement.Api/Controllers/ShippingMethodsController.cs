using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class ShippingMethodsController
{
    public static void MapShippingMethodsController(this WebApplication app)
    {
        var group = app.MapGroup("/api/shipping-methods").WithTags("Shipping Methods");

        group.MapGet("/", async (string language, IShippingMethodService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetShippingMethods(language, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapPost("/", async (CreateShippingMethodRequestDto requestDto, IShippingMethodService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateShippingMethod(requestDto, cancellationToken);

            return Results.Created("/api/shipping-methods", result);
        }).RequireAuthorization(Policies.ShopTeam);
    }
}
