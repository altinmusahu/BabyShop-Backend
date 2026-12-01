using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class AgeRangesController
{
    public static void MapAgeRangesController(this WebApplication app)
    {
        var group = app.MapGroup("/api/age-ranges").WithTags("Age Ranges");

        group.MapGet("/", async (IAgeRangeService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetAgeRanges(cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapPost("/", async (CreateAgeRangeRequestDto requestDto, IAgeRangeService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateAgeRange(requestDto, cancellationToken);

            return Results.Created($"/api/age-ranges/{result.Id}", result);
        }).RequireAuthorization(Policies.ShopTeam);

        group.MapPut("/edit-age-range", async (EditAgeRangeRequestDto requestDto, IAgeRangeService service, CancellationToken cancellationToken) =>
        {
            await service.EditAgeRange(requestDto, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.ShopTeam)
          .Accepts<EditAgeRangeRequestDto>("application/json");

        group.MapDelete("/delete-age-range", async (Guid id, IAgeRangeService service, CancellationToken cancellationToken) =>
        {
            await service.DeleteAgeRange(id, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.ShopTeam);
    }
}
