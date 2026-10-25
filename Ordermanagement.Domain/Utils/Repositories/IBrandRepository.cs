using Ordermanagement.Domain.Entities;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IBrandRepository
{
    /// <summary>
    /// Creates a Brand in database
    /// </summary>
    Task CreateBrand(Brand brand, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Brand with this slug exists
    /// </summary>
    Task<bool> SlugExists(string slug, CancellationToken cancellationToken);

    /// <summary>
    /// Returns all Brands ordered by name
    /// </summary>
    Task<List<BrandResponseDto>> GetBrands(CancellationToken cancellationToken);

    /// <summary>
    /// Returns a Brand by id, or null
    /// </summary>
    Task<BrandResponseDto?> GetBrandById(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the tracked Brand entity to change it, or null
    /// </summary>
    Task<Brand?> GetBrandForUpdate(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if any Product uses the Brand
    /// </summary>
    Task<bool> HasProducts(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Saves the changes made to tracked entities
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a Brand from database
    /// </summary>
    Task DeleteBrand(Brand brand, CancellationToken cancellationToken);
}
