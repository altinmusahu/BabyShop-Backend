using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IAgeRangeService
{
    /// <summary>
    /// Creates an Age Range
    /// </summary>
    Task<CreatedResponseDto> CreateAgeRange(CreateAgeRangeRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all Age Ranges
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
