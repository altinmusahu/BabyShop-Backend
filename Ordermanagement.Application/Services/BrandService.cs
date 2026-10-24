using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using Ordermanagement.Domain.Entities;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class BrandService(IBrandRepository repository, IFileService fileService) : IBrandService
{
    ///<inheritdoc />
    public async Task<BrandResponseDto> CreateBrand(CreateBrandRequestDto requestDto, FileUploadRequestDto? logo, CancellationToken cancellationToken)
    {
        var slug = requestDto.Slug.Trim().ToLowerInvariant();

        if (await repository.SlugExists(slug, cancellationToken))
            throw new BusinessRuleException($"A brand with slug '{slug}' already exists.");

        var uploadedLogo = logo is null
            ? null
            : await fileService.Upload(FileFolder.BrandLogos, logo.Content, logo.FileName, logo.Length, cancellationToken);

        var brand = Brand.Create(requestDto.Name.Trim(), slug, uploadedLogo?.Url);

        try
        {
            await repository.CreateBrand(brand, cancellationToken);
        }
        catch when (uploadedLogo is not null)
        {
            // The brand was not saved, so don't leave an orphaned logo in the bucket
            await fileService.Delete(uploadedLogo.Key, CancellationToken.None);
            throw;
        }

        return new BrandResponseDto(brand.Id, brand.Name, brand.Slug, brand.LogoUrl, brand.IsActive);
    }

    ///<inheritdoc />
    public Task<List<BrandResponseDto>> GetBrands(CancellationToken cancellationToken)
        => repository.GetBrands(cancellationToken);

    ///<inheritdoc />
    public async Task<BrandResponseDto> GetBrandById(Guid id, CancellationToken cancellationToken)
        => await repository.GetBrandById(id, cancellationToken) ?? throw new NotFoundException(nameof(Brand), id);
}
