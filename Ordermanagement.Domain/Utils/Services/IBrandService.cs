using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IBrandService
{
    /// <summary>
    /// Creates a Brand and uploads its logo to the file storage
    /// </summary>
    /// <param name="requestDto">Request Dto</param>
    /// <param name="logo">Logo image, optional</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns><seealso cref="BrandResponseDto"/> with the relative LogoUrl</returns>
    Task<BrandResponseDto> CreateBrand(CreateBrandRequestDto requestDto, FileUploadRequestDto? logo, CancellationToken cancellationToken);

    /// <summary>
    /// Updates a Brand. A new logo replaces the old one, which is then deleted from the file storage
    /// </summary>
    /// <param name="id">Brand Id</param>
    /// <param name="requestDto">Request Dto</param>
    /// <param name="logo">New logo image, optional</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns><seealso cref="BrandResponseDto"/> with the relative LogoUrl</returns>
    Task<BrandResponseDto> UpdateBrand(Guid id, UpdateBrandRequestDto requestDto, FileUploadRequestDto? logo, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a Brand without products, together with its logo in the file storage
    /// </summary>
    /// <param name="id">Brand Id</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    Task DeleteBrand(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all Brands
    /// </summary>
    Task<List<BrandResponseDto>> GetBrands(CancellationToken cancellationToken);

    /// <summary>
    /// Gets a Brand by id
    /// </summary>
    Task<BrandResponseDto> GetBrandById(Guid id, CancellationToken cancellationToken);
}
