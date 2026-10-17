using System.Security.Claims;
using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class GiftListsController
{
    public static void MapGiftListsController(this WebApplication app)
    {
        var group = app.MapGroup("/api/gift-lists").WithTags("Gift Lists");

        // Friends and family open the list from its link without an account
        group.MapGet("/shared/{shareCode}", async (string shareCode, IGiftListService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetGiftListByShareCode(shareCode, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapPost("/", async (CreateGiftListRequestDto requestDto, ClaimsPrincipal user, IGiftListService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.CreateGiftList(requestDto with { OwnerUserId = user.GetRequiredUserId() }, cancellationToken);

            return Results.Created($"/api/gift-lists/{result.Id}", result);
        });

        group.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal user, IGiftListService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetGiftListById(id, cancellationToken);

            user.EnsureOwnerOrStaff(result.OwnerUserId);

            return Results.Ok(result);
        });

        // Without userId: the lists of the logged in user
        group.MapGet("/", async (Guid? userId, ClaimsPrincipal user, IGiftListService service, CancellationToken cancellationToken) =>
        {
            var ownerUserId = userId ?? user.GetRequiredUserId();
            user.EnsureOwnerOrStaff(ownerUserId);

            var result = await service.GetGiftListsForUser(ownerUserId, cancellationToken);

            return Results.Ok(result);
        });

        group.MapPost("/{id:guid}/items", async (Guid id, AddGiftListItemRequestDto requestDto, ClaimsPrincipal user, IGiftListService service,
            CancellationToken cancellationToken) =>
        {
            var giftList = await service.GetGiftListById(id, cancellationToken);
            user.EnsureOwnerOrStaff(giftList.OwnerUserId);

            var result = await service.AddItem(id, requestDto, cancellationToken);

            return Results.Created($"/api/gift-lists/{id}", result);
        });
    }
}
