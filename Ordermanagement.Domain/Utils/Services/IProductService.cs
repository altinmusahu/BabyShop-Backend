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
    /// Adds an Image to a Product
    /// </summary>
    Task<CreatedResponseDto> AddImage(Guid productId, CreateProductImageRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one page of Products in a language
    /// </summary>
    Task<PagedResponse<ProductListItemResponseDto>> GetProducts(string language, Guid? categoryId, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a Product with its variants and images in a language
    /// </summary>
    Task<ProductDetailsResponseDto> GetProductById(Guid productId, string language, CancellationToken cancellationToken);
}
