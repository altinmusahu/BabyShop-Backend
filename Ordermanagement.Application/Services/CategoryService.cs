using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using Ordermanagement.Domain.Entities;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class CategoryService(ICategoryRepository repository) : ICategoryService
{
    ///<inheritdoc />
    public async Task CreateCategoryTranslations(List<CreateCategoryTranslationsRequestDto> requestDtos, CancellationToken cancellationToken)
    {
        // 1. We need to create a Category first
        var category = Category.Create(1, null);

        List<CategoryTranslations> categoriesTranslations = new List<CategoryTranslations>();

        foreach(var item in requestDtos)
        {
            var categoryTranslations = CategoryTranslations.Create(category, item.Language, item.Name, item.Description, item.MetaTitle, item.MetaDescription);
            categoriesTranslations.Add(categoryTranslations);
        }

        await repository.CreateCategories(categoriesTranslations, cancellationToken);

    }

    ///<inheritdoc />
    public async Task Delete(Guid categoryId, CancellationToken cancellationToken)
    {
        await repository.Delete(categoryId, cancellationToken);
    }

    ///<inheritdoc />
    public async Task<List<CategoryTanslationsResponseDto>> GetCategoryTranslationsInList(string language, CancellationToken cancellationToken)
    {
        return await repository.GetCategoriesByLanguage(language, cancellationToken);
    }

    ///<inheritdoc />
    public async Task Update(UpdateCategoryTranslationRequestDto requestDto, CancellationToken cancellationToken)
    {
        await repository.Update(requestDto, cancellationToken);
    }
}
