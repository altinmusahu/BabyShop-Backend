using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/brands")]
public class BrandsController(IBrandService brandService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreatedResponseDto>> CreateBrand(CreateBrandRequestDto requestDto, CancellationToken cancellationToken)
    {
        var created = await brandService.CreateBrand(requestDto, cancellationToken);
        return CreatedAtAction(nameof(GetBrandById), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<ActionResult<List<BrandResponseDto>>> GetBrands(CancellationToken cancellationToken)
        => await brandService.GetBrands(cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BrandResponseDto>> GetBrandById(Guid id, CancellationToken cancellationToken)
        => await brandService.GetBrandById(id, cancellationToken);
}
