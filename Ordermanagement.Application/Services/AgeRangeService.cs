using BabyShop.Domain.Entities;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class AgeRangeService(IAgeRangeRepository repository) : IAgeRangeService
{
    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreateAgeRange(CreateAgeRangeRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.MinMonths < 0 || requestDto.MaxMonths < requestDto.MinMonths)
            throw new BusinessRuleException("MinMonths must be 0 or more and MaxMonths must not be less than MinMonths.");

        var code = requestDto.Code.Trim();

        if (await repository.CodeExists(code, cancellationToken))
            throw new BusinessRuleException($"An age range with code '{code}' already exists.");

        var ageRange = AgeRanges.Create(code, requestDto.Label, requestDto.MinMonths, requestDto.MaxMonths, requestDto.SizeLabel, requestDto.SortOrder);

        await repository.CreateAgeRange(ageRange, cancellationToken);

        return new CreatedResponseDto(ageRange.Id);
    }

    ///<inheritdoc />
    public Task<List<AgeRangeResponseDto>> GetAgeRanges(CancellationToken cancellationToken)
        => repository.GetAgeRanges(cancellationToken);
}
