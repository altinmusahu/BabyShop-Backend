using BabyShop.Domain.Utils.Services;

namespace BabyShop.Api.Controllers;

public static class AgeRangesController
{
    public static void MapAgeRangesCrontroller(this WebApplication app)
    {
        app.MapGet("/", async (IAgeRangeService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetAgeRanges(cancellationToken);

            return Results.Ok(result);
        }).WithTags("Age Ranges");
    }
}
