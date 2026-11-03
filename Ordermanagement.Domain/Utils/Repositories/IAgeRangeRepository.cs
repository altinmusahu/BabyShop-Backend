using BabyShop.Domain.Entities;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IAgeRangeRepository
{
    /// <summary>
    /// Creates an Age Range in database
    /// </summary>
    Task CreateAgeRange(AgeRanges ageRange, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if an Age Range with this code exists
    /// </summary>
    Task<bool> CodeExists(string code, CancellationToken cancellationToken);

    /// <summary>
    /// Returns all Age Ranges ordered by sort order
    /// </summary>
    Task<List<AgeRangeResponseDto>> GetAgeRanges(CancellationToken cancellationToken);

    /// <summary>
    /// Edits age range
    /// </summary>
    Task EditAgeRange(EditAgeRangeRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes age range
    /// </summary>
    Task DeleteAgeRange(Guid id, CancellationToken cancellationToken);
}
