using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class CategoriesController
{
    public static void MapCategoriesController(this WebApplication app)
    {
        var group = app.MapGroup("/api/categories").WithTags("Categories");

        group.MapGet("/", async (string language, ICategoryService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetCategoryTranslationsInList(language, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();

        group.MapPost("/", async ([FromBody] List<CreateCategoryTranslationsRequestDto> requestDtos, ICategoryService service,
            CancellationToken cancellationToken) =>
        {
            await service.CreateCategoryTranslations(requestDtos, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.Staff);
    }
}
