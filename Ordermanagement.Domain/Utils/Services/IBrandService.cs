using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IBrandService
{
    /// <summary>
    /// Creates a Brand
    /// </summary>
    Task<CreatedResponseDto> CreateBrand(CreateBrandRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all Brands
    /// </summary>
    Task<List<BrandResponseDto>> GetBrands(CancellationToken cancellationToken);

    /// <summary>
    /// Gets a Brand by id
    /// </summary>
    Task<BrandResponseDto> GetBrandById(Guid id, CancellationToken cancellationToken);
}
