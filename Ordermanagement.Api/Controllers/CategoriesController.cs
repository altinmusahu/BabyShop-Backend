using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    /// <summary>
    /// Creates a Category with one translation per language
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateCategory(List<CreateCategoryTranslationsRequestDto> requestDtos, CancellationToken cancellationToken)
    {
        await categoryService.CreateCategoryTranslations(requestDtos, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Gets all Categories in a language
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<CategoryTanslationsResponseDto>>> GetCategories([FromQuery] string language, CancellationToken cancellationToken)
        => await categoryService.GetCategoryTranslationsInList(language, cancellationToken);
}
