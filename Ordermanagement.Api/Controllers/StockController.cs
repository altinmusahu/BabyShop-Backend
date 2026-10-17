using System.Security.Claims;
using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class StockController
{
    public static void MapStockController(this WebApplication app)
    {
        var group = app.MapGroup("/api/variants/{variantId:guid}/stock").WithTags("Stock").RequireAuthorization(Policies.Staff);

        group.MapGet("/", async (Guid variantId, IStockService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetStock(variantId, cancellationToken);

            return Results.Ok(result);
        });

        group.MapPost("/adjustments", async (Guid variantId, AdjustStockRequestDto requestDto, ClaimsPrincipal user, IStockService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.AdjustStock(variantId, requestDto with { CreatedByUserId = user.GetRequiredUserId() }, cancellationToken);

            return Results.Ok(result);
        });

        group.MapGet("/movements", async (Guid variantId, IStockService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetMovements(variantId, cancellationToken);

            return Results.Ok(result);
        });
    }
}
