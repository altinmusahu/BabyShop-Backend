using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using Ordermanagement.Domain.Entities;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class BrandService(IBrandRepository repository) : IBrandService
{
    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreateBrand(CreateBrandRequestDto requestDto, CancellationToken cancellationToken)
    {
        var slug = requestDto.Slug.Trim().ToLowerInvariant();

        if (await repository.SlugExists(slug, cancellationToken))
            throw new BusinessRuleException($"A brand with slug '{slug}' already exists.");

        var brand = Brand.Create(requestDto.Name.Trim(), slug, requestDto.LogoUrl);

        await repository.CreateBrand(brand, cancellationToken);

        return new CreatedResponseDto(brand.Id);
    }

    ///<inheritdoc />
    public Task<List<BrandResponseDto>> GetBrands(CancellationToken cancellationToken)
        => repository.GetBrands(cancellationToken);

    ///<inheritdoc />
    public async Task<BrandResponseDto> GetBrandById(Guid id, CancellationToken cancellationToken)
        => await repository.GetBrandById(id, cancellationToken) ?? throw new NotFoundException(nameof(Brand), id);
}
