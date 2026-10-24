using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Ordermanagement.Domain.Entities;
using BabyShop.Domain.Dto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class CategoryRepository(BabyShopDbContext context, ILogger<CategoryRepository> logger) : ICategoryRepository
{
    ///<inheritdoc />
    public async Task CreateCategories(List<CategoryTranslations> categories, CancellationToken cancellationToken)
    {
        await context.Set<CategoryTranslations>().AddRangeAsync(categories, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public async Task CreateCategory(CategoryTranslations categoryTranslations, CancellationToken cancellationToken)
    {
        await context.Set<CategoryTranslations>().AddAsync(categoryTranslations, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public async Task Delete(Guid categoryId, CancellationToken cancellationToken)
    {
        await context.CategoryTranslations
            .Where(data => data.CategoryId == categoryId)
            .ExecuteDeleteAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<List<CategoryTanslationsResponseDto>> GetCategoriesByLanguage(string language, CancellationToken cancellationToken)
    {
        return context.CategoryTranslations
            .AsNoTracking()
            .Where(data => data.Language == language)
            .Select(k => new CategoryTanslationsResponseDto(k.Id, k.CategoryId, k.Language, k.Name, k.Description, k.MetaTitle, k.MetaDescription))
            .ToListAsync(cancellationToken);
    }

    ///<inheritdoc />
    public async Task Update(RecordRequestDto.UpdateCategoryTranslationRequestDto requestDto, CancellationToken cancellationToken)
    {
        await context.CategoryTranslations
            .Where(data => data.Id == requestDto.CategoryTranslationId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(k => k.Name, requestDto.Name)
                .SetProperty(k => k.MetaTitle, requestDto.MetaTitle)
                .SetProperty(k => k.Description, requestDto.Description)
                .SetProperty(k => k.MetaDescription, requestDto.MetaDescription), cancellationToken);
    }
}
