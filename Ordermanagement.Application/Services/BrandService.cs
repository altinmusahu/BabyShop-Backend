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
        var slug = NormalizeSlug(requestDto.Slug);

        if (await repository.SlugExists(slug, cancellationToken))
            throw new BusinessRuleException($"A brand with slug '{slug}' already exists.");

        var newLogoUrl = await UploadLogo(logo, cancellationToken);

        var brand = Brand.Create(requestDto.Name.Trim(), slug, newLogoUrl);

        try
        {
            await repository.CreateBrand(brand, cancellationToken);
        }
        catch
        {
            // The brand was not saved, so don't leave an orphaned logo in the bucket
            await fileService.TryDeleteByUrl(newLogoUrl);
            throw;
        }

        return ToResponse(brand);
    }

    ///<inheritdoc />
    public Task<List<BrandResponseDto>> GetBrands(CancellationToken cancellationToken)
        => repository.GetBrands(cancellationToken);

    ///<inheritdoc />
    public async Task<BrandResponseDto> GetBrandById(Guid id, CancellationToken cancellationToken)
        => await repository.GetBrandById(id, cancellationToken) ?? throw new NotFoundException(nameof(Brand), id);

    ///<inheritdoc />
    public async Task<BrandResponseDto> UpdateBrand(Guid id, UpdateBrandRequestDto requestDto, FileUploadRequestDto? logo, CancellationToken cancellationToken)
    {
        if (logo is not null && requestDto.RemoveLogo)
            throw new BusinessRuleException("Send either a new logo or RemoveLogo, not both.");

        var brand = await repository.GetBrandForUpdate(id, cancellationToken) ?? throw new NotFoundException(nameof(Brand), id);

        var slug = NormalizeSlug(requestDto.Slug);

        if (slug != brand.Slug && await repository.SlugExists(slug, cancellationToken))
            throw new BusinessRuleException($"A brand with slug '{slug}' already exists.");

        var oldLogoUrl = brand.LogoUrl;
        var newLogoUrl = await UploadLogo(logo, cancellationToken);

        brand.Update(requestDto.Name.Trim(), slug, requestDto.IsActive);

        if (newLogoUrl is not null || requestDto.RemoveLogo)
            brand.ChangeLogo(newLogoUrl);

        try
        {
            await repository.SaveChanges(cancellationToken);
        }
        catch
        {
            // The brand still points to the old logo, so only the new upload has to go
            await fileService.TryDeleteByUrl(newLogoUrl);
            throw;
        }

        // Delete the replaced logo only after the database no longer points to it
        if (brand.LogoUrl != oldLogoUrl)
            await fileService.TryDeleteByUrl(oldLogoUrl);

        return ToResponse(brand);
    }

    ///<inheritdoc />
    public async Task DeleteBrand(Guid id, CancellationToken cancellationToken)
    {
        var brand = await repository.GetBrandForUpdate(id, cancellationToken) ?? throw new NotFoundException(nameof(Brand), id);

        if (await repository.HasProducts(id, cancellationToken))
            throw new BusinessRuleException("This brand still has products. Move or delete them first, or deactivate the brand instead.");

        await repository.DeleteBrand(brand, cancellationToken);

        await fileService.TryDeleteByUrl(brand.LogoUrl);
    }

    private async Task<string?> UploadLogo(FileUploadRequestDto? logo, CancellationToken cancellationToken)
        => logo is null
            ? null
            : (await fileService.Upload(FileFolder.BrandLogos, logo.Content, logo.FileName, logo.Length, cancellationToken)).Url;

    private static string NormalizeSlug(string slug) => slug.Trim().ToLowerInvariant();

    private static BrandResponseDto ToResponse(Brand brand)
        => new(brand.Id, brand.Name, brand.Slug, brand.LogoUrl, brand.IsActive);
}
