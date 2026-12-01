using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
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

        group.MapPost("/", async ([FromBody] List<CreateCategoryTranslationsRequestDto> requestDtos, ICategoryService service, CancellationToken cancellationToken) =>
        {
            await service.CreateCategoryTranslations(requestDtos, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.ShopTeam);

        group.MapDelete("/delete-category", async (Guid categoryId, ICategoryService service, CancellationToken cancellationToken) =>
        {
            await service.Delete(categoryId, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.ShopTeam);

        group.MapPut("/edit-category", async (UpdateCategoryTranslationRequestDto requestDto, ICategoryService service, CancellationToken cancellationToken) =>
        {
            await service.Update(requestDto, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.ShopTeam)
          .Accepts<UpdateCategoryTranslationRequestDto>("application/json");
    }
}
