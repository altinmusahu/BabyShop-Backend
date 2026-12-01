using BabyShop.Domain.Entities;
using BabyShop.Domain.Pagination;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IProductRepository
{
    /// <summary>
    /// Creates a Product (with its translations) in database
    /// </summary>
    Task CreateProduct(Product product, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a Variant and an empty stock row for it
    /// </summary>
    Task CreateVariant(ProductVariant variant, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a Product Image in database, saving the changes to tracked images in the same save
    /// </summary>
    Task CreateImage(ProductImages image, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the tracked Product entity to change it, or null
    /// </summary>
    Task<Product?> GetProductForUpdate(Guid productId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the tracked translation of a Product in a language, or null
    /// </summary>
    Task<ProductTranslations?> GetTranslationForUpdate(Guid productId, string language, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a translation to be inserted by the next <see cref="SaveChanges"/>
    /// </summary>
    Task AddTranslation(ProductTranslations translation, CancellationToken cancellationToken);

    /// <summary>
    /// Saves the changes made to tracked entities
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);

    /// <summary>
    /// Returns the tracked primary images of a Product, to change them
    /// </summary>
    Task<List<ProductImages>> GetPrimaryImagesForUpdate(Guid productId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Product exists
    /// </summary>
    Task<bool> ProductExists(Guid productId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Category exists
    /// </summary>
    Task<bool> CategoryExists(Guid categoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Brand exists
    /// </summary>
    Task<bool> BrandExists(Guid brandId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if an Age Range exists
    /// </summary>
    Task<bool> AgeRangeExists(Guid ageRangeId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a barcode is already used by a Variant
    /// </summary>
    Task<bool> BarcodeExists(string barcode, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Variant belongs to a Product
    /// </summary>
    Task<bool> VariantBelongsToProduct(Guid productId, Guid variantId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns one page of Products in a language, optionally filtered by Category
    /// </summary>
    Task<PagedResponse<ProductListItemResponseDto>> GetProducts(string language, Guid? categoryId, int page, int pageSize, Guid? supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a Product with its variants and images in a language, or null
    /// </summary>
    Task<ProductDetailsResponseDto?> GetProductDetails(Guid productId, string language, CancellationToken cancellationToken);

    /// <summary>
    /// The supplier of a Product, or null when it has none or does not exist
    /// </summary>
    Task<Guid?> GetProductSupplierId(Guid productId, CancellationToken cancellationToken);
}
