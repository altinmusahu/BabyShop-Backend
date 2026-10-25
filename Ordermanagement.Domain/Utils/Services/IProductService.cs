using BabyShop.Domain.Pagination;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IProductService
{
    /// <summary>
    /// Creates a Product with its translations
    /// </summary>
    Task<CreatedResponseDto> CreateProduct(CreateProductRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a Variant to a Product
    /// </summary>
    Task<CreatedResponseDto> AddVariant(Guid productId, CreateProductVariantRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Uploads an Image to the file storage and adds it to a Product. A primary image replaces the current primary one
    /// </summary>
    /// <param name="productId">Product Id</param>
    /// <param name="requestDto">Request Dto</param>
    /// <param name="image">Image file, required</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns><seealso cref="ProductImageResponseDto"/> with the relative FileUrl</returns>
    Task<ProductImageResponseDto> AddImage(Guid productId, CreateProductImageRequestDto requestDto, FileUploadRequestDto? image,
        CancellationToken cancellationToken);

    /// <summary>
    /// Gets one page of Products in a language
    /// </summary>
    Task<PagedResponse<ProductListItemResponseDto>> GetProducts(string language, Guid? categoryId, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a Product with its variants and images in a language
    /// </summary>
    Task<ProductDetailsResponseDto> GetProductById(Guid productId, string language, CancellationToken cancellationToken);
}
