using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface ICategoryService
{
    /// <summary>
    /// Creates Category Translations
    /// </summary>
    /// <param name="requestDto">Request Dto</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    Task CreateCategoryTranslations(List<CreateCategoryTranslationsRequestDto> requestDtos, CancellationToken cancellationToken);

    /// <summary>
    /// Gets Category Translations In List
    /// </summary>
    /// <param name="language">language</param>
    /// <param name="cancellationToken">cancellation token</param>
    /// <returns><seealso cref="List{T}"/>CategoryTanslationsResponseDto</returns>
    Task<List<CategoryTanslationsResponseDto>> GetCategoryTranslationsInList(string language, CancellationToken cancellationToken);
}
