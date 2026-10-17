using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/age-ranges")]
public class AgeRangesController(IAgeRangeService ageRangeService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreatedResponseDto>> CreateAgeRange(CreateAgeRangeRequestDto requestDto, CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await ageRangeService.CreateAgeRange(requestDto, cancellationToken));

    [HttpGet]
    public async Task<ActionResult<List<AgeRangeResponseDto>>> GetAgeRanges(CancellationToken cancellationToken)
        => await ageRangeService.GetAgeRanges(cancellationToken);
}
