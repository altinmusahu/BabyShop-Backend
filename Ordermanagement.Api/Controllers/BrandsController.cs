using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class BrandsController
{
    public static void MapBrandsController(this WebApplication app)
    {
        var group = app.MapGroup("/api/brands").WithTags("Brands");

        group.MapGet("/", async (IBrandService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetBrands(cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapGet("/{id:guid}", async (Guid id, IBrandService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetBrandById(id, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapPost("/", async (CreateBrandRequestDto requestDto, IBrandService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateBrand(requestDto, cancellationToken);

            return Results.Created($"/api/brands/{result.Id}", result);
        }).RequireAuthorization(Policies.Staff);
    }
}
