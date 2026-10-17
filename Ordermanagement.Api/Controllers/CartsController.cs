using System.Security.Claims;
using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class CartsController
{
    public static void MapCartsController(this WebApplication app)
    {
        // Guests can shop too: a guest cart is open to whoever has its id, a member cart only to its owner
        var group = app.MapGroup("/api/carts").WithTags("Carts").AllowAnonymous();

        group.MapPost("/", async (CreateCartRequestDto requestDto, ClaimsPrincipal user, ICartService service, CancellationToken cancellationToken) =>
        {
            var userId = user.GetUserId();

            // Logged in: the cart belongs to the user. Guest: identified by the AnonymousId cookie value
            var result = await service.GetOrCreateCart(userId is not null
                ? requestDto with { UserId = userId, AnonymousId = null }
                : requestDto with { UserId = null }, cancellationToken);

            return Results.Ok(result);
        });

        group.MapGet("/{id:guid}", async (Guid id, string language, ClaimsPrincipal user, ICartService service, CancellationToken cancellationToken) =>
        {
            user.EnsureCanAccess(await service.GetCartOwnerId(id, cancellationToken));

            var result = await service.GetCart(id, language, cancellationToken);

            return Results.Ok(result);
        });

        group.MapPost("/{id:guid}/items", async (Guid id, AddCartItemRequestDto requestDto, ClaimsPrincipal user, ICartService service,
            CancellationToken cancellationToken) =>
        {
            user.EnsureCanAccess(await service.GetCartOwnerId(id, cancellationToken));

            await service.AddItem(id, requestDto, cancellationToken);

            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}/items/{itemId:guid}", async (Guid id, Guid itemId, ClaimsPrincipal user, ICartService service,
            CancellationToken cancellationToken) =>
        {
            user.EnsureCanAccess(await service.GetCartOwnerId(id, cancellationToken));

            await service.RemoveItem(id, itemId, cancellationToken);

            return Results.NoContent();
        });
    }
}
