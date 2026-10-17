using Ordermanagement.Domain.Entities;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface ICategoryRepository
{
    /// <summary>
    /// Create Category in database
    /// </summary>
    /// <param name="categoryTranslations">Category Translations</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    Task CreateCategory(CategoryTranslations categoryTranslations, CancellationToken cancellationToken);

    /// <summary>
    /// Creates categories in database
    /// </summary>
    /// <param name="categories">categories</param>
    /// <param name="cancellationToken">cancellation token</param>
    Task CreateCategories(List<CategoryTranslations> categories, CancellationToken cancellationToken);

    /// <summary>
    /// Returns categories by language from db
    /// </summary>
    /// <param name="language">language</param>
    /// <param name="cancellationToken">cancellation token</param>
    /// <returns><seealso cref="List{T}"/>CategoryTranslations</returns>
    Task<List<CategoryTanslationsResponseDto>> GetCategoriesByLanguage(string language, CancellationToken cancellationToken);
}
