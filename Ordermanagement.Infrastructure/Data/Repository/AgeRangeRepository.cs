using BabyShop.Domain.Entities;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class AgeRangeRepository(BabyShopDbContext context) : IAgeRangeRepository
{
    ///<inheritdoc />
    public async Task CreateAgeRange(AgeRanges ageRange, CancellationToken cancellationToken)
    {
        await context.AgeRanges.AddAsync(ageRange, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<bool> CodeExists(string code, CancellationToken cancellationToken)
        => context.AgeRanges.AnyAsync(a => a.Code == code, cancellationToken);

    ///<inheritdoc />
    public Task<List<AgeRangeResponseDto>> GetAgeRanges(CancellationToken cancellationToken)
        => context.AgeRanges
            .AsNoTracking()
            .OrderBy(a => a.SortOrder)
            .Select(a => new AgeRangeResponseDto(a.Id, a.Code, a.Label, a.MinMonths, a.MaxMonths, a.SizeLabel, a.SortOrder))
            .ToListAsync(cancellationToken);
}
