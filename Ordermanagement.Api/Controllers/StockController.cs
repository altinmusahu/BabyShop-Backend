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

        group.MapGet("/", async (Guid variantId, ClaimsPrincipal user, IStockService service, CancellationToken cancellationToken) =>
        {
            await user.EnsureCanReachVariant(variantId, service, cancellationToken);

            var result = await service.GetStock(variantId, cancellationToken);

            return Results.Ok(result);
        });

        group.MapPost("/adjustments", async (Guid variantId, AdjustStockRequestDto requestDto, ClaimsPrincipal user, IStockService service,
            CancellationToken cancellationToken) =>
        {
            await user.EnsureCanReachVariant(variantId, service, cancellationToken);

            var result = await service.AdjustStock(variantId, requestDto with { CreatedByUserId = user.GetRequiredUserId() }, cancellationToken);

            return Results.Ok(result);
        });

        group.MapGet("/movements", async (Guid variantId, ClaimsPrincipal user, IStockService service, CancellationToken cancellationToken) =>
        {
            await user.EnsureCanReachVariant(variantId, service, cancellationToken);

            var result = await service.GetMovements(variantId, cancellationToken);

            return Results.Ok(result);
        });

        // "Tell me when it's back" on a sold-out size. The e-mail is in the customer's language (Accept-Language)
        app.MapPost("/api/variants/{variantId:guid}/stock-alerts", async (Guid variantId, CreateStockAlertRequestDto requestDto, HttpRequest request,
            IStockAlertService service, CancellationToken cancellationToken) =>
        {
            var languages = request.GetTypedHeaders().AcceptLanguage.OrderByDescending(l => l.Quality ?? 1).Select(l => l.Value.ToString());

            await service.CreateAlert(variantId, requestDto, languages, cancellationToken);

            return Results.NoContent();
        }).WithTags("Stock").AllowAnonymous();

        var listGroup = app.MapGroup("/api/stock").WithTags("Stock").RequireAuthorization(Policies.Staff);

        // Every variant with its stock for the admin stock screen, filtered, searched, sorted and paged in the database
        listGroup.MapGet("/", async (string language, ClaimsPrincipal user, IStockService service, CancellationToken cancellationToken, string view = "tous",
            string? q = null, string? sort = null, int page = 1, int pageSize = 25, Guid? supplierId = null) =>
        {
            var result = await service.GetStockList(language, view, q, sort, page, pageSize, user.ResolveSupplierScope(supplierId),
                cancellationToken);

            return Results.Ok(result);
        });
    }
}
