using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class ProductService(IProductRepository repository, IFileService fileService) : IProductService
{
    private const int MaxPageSize = 100;

    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreateProduct(CreateProductRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.Translations.Count == 0)
            throw new BusinessRuleException("A product needs at least one translation.");

        if (requestDto.Translations.GroupBy(t => t.Language).Any(g => g.Count() > 1))
            throw new BusinessRuleException("Each language can only have one translation.");

        if (requestDto.VatRate is < 0 or >= 100)
            throw new BusinessRuleException("VatRate must be a percentage between 0 and 99.99 (e.g. 8.1).");

        if (!await repository.CategoryExists(requestDto.CategoryId, cancellationToken))
            throw new NotFoundException("Category", requestDto.CategoryId);

        if (!await repository.BrandExists(requestDto.BrandId, cancellationToken))
            throw new NotFoundException("Brand", requestDto.BrandId);

        var product = Product.Create(requestDto.CategoryId, requestDto.BrandId, requestDto.Status, requestDto.VatRate, requestDto.IsOrganic,
            requestDto.IsFeatured, requestDto.PublishedAt);

        // ProductId is filled in by EF when the product is saved
        foreach (var item in requestDto.Translations)
        {
            product.ProductTranslations.Add(ProductTranslations.Create(product.Id, item.Language, item.Name, item.Description, item.MetaTitle, item.MetaDescription));
        }

        await repository.CreateProduct(product, cancellationToken);

        return new CreatedResponseDto(product.Id);
    }

    ///<inheritdoc />
    public async Task<CreatedResponseDto> AddVariant(Guid productId, CreateProductVariantRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.Price < 0)
            throw new BusinessRuleException("Price cannot be negative.");

        if (!await repository.ProductExists(productId, cancellationToken))
            throw new NotFoundException(nameof(Product), productId);

        if (requestDto.AgeRangeId is not null && !await repository.AgeRangeExists(requestDto.AgeRangeId.Value, cancellationToken))
            throw new NotFoundException("AgeRange", requestDto.AgeRangeId.Value);

        if (await repository.BarcodeExists(requestDto.Barcode, cancellationToken))
            throw new BusinessRuleException($"Barcode '{requestDto.Barcode}' is already used.");

        var variant = ProductVariant.Create(productId, requestDto.Barcode, requestDto.AgeRangeId, requestDto.Size, requestDto.Color, requestDto.Price,
            requestDto.WeightGrams, requestDto.SortOrder);

        await repository.CreateVariant(variant, cancellationToken);

        return new CreatedResponseDto(variant.Id);
    }

    ///<inheritdoc />
    public async Task<ProductImageResponseDto> AddImage(Guid productId, CreateProductImageRequestDto requestDto, FileUploadRequestDto? image,
        CancellationToken cancellationToken)
    {
        if (!await repository.ProductExists(productId, cancellationToken))
            throw new NotFoundException(nameof(Product), productId);

        if (!await repository.VariantBelongsToProduct(productId, requestDto.ProductVariantId, cancellationToken))
            throw new BusinessRuleException("The variant does not belong to this product.");

        if (image is null)
            throw new BusinessRuleException("An image file is required.");

        // A product has at most one primary image; the old ones are saved together with the new image
        if (requestDto.IsPrimary)
        {
            foreach (var primaryImage in await repository.GetPrimaryImagesForUpdate(productId, cancellationToken))
                primaryImage.UnsetPrimary();
        }

        var uploaded = await fileService.Upload(FileFolder.ProductImages, image.Content, image.FileName, image.Length, cancellationToken);

        var productImage = ProductImages.Create(productId, requestDto.ProductVariantId, uploaded.Url!, requestDto.IsPrimary);

        try
        {
            await repository.CreateImage(productImage, cancellationToken);
        }
        catch
        {
            // The image was not saved, so don't leave an orphaned file in the bucket
            await fileService.TryDeleteByUrl(uploaded.Url);
            throw;
        }

        return new ProductImageResponseDto(productImage.Id, productImage.ProductVariantId, productImage.FileUrl, productImage.IsPrimary);
    }

    ///<inheritdoc />
    public Task<PagedResponse<ProductListItemResponseDto>> GetProducts(string language, Guid? categoryId, int page, int pageSize,
        CancellationToken cancellationToken)
        => repository.GetProducts(language, categoryId, Math.Max(page, 1), Math.Clamp(pageSize, 1, MaxPageSize), cancellationToken);

    ///<inheritdoc />
    public async Task<ProductDetailsResponseDto> GetProductById(Guid productId, string language, CancellationToken cancellationToken)
        => await repository.GetProductDetails(productId, language, cancellationToken) ?? throw new NotFoundException(nameof(Product), productId);
}
