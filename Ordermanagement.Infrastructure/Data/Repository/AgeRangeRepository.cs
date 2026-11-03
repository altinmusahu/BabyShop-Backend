using BabyShop.Domain.Dto;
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

    ///<inheritdoc />
    public async Task EditAgeRange(RecordRequestDto.EditAgeRangeRequestDto requestDto, CancellationToken cancellationToken)
    {
        await context.AgeRanges
            .Where(data => data.Id == requestDto.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(k => k.Code, requestDto.Code)
                .SetProperty(k => k.Label, requestDto.Label)
                .SetProperty(k => k.MinMonths, requestDto.MinMonths)
                .SetProperty(k => k.MaxMonths, requestDto.MaxMonths)
                .SetProperty(k => k.SizeLabel, requestDto.SizeLabel)
                .SetProperty(k => k.SortOrder, requestDto.SortOrder), cancellationToken);
    }

    ///<inheritdoc />
    public async Task DeleteAgeRange(Guid id, CancellationToken cancellationToken)
    {
        await context.AgeRanges
            .Where(data => data.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
