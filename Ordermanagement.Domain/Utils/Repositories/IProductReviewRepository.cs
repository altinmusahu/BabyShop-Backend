using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IProductReviewRepository
{
    /// <summary>
    /// Creates a Product Review in database
    /// </summary>
    Task CreateReview(ProductReview review, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if the User already reviewed the Product
    /// </summary>
    Task<bool> ReviewExists(Guid productId, Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Product exists
    /// </summary>
    Task<bool> ProductExists(Guid productId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a User exists
    /// </summary>
    Task<bool> UserExists(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks that the Order Item was bought by the User and is a variant of the Product
    /// </summary>
    Task<bool> IsPurchaseOf(Guid orderItemId, Guid userId, Guid productId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a tracked Review for changes, or null
    /// </summary>
    Task<ProductReview?> GetReviewById(Guid reviewId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns Reviews, filtered by Product and/or Status, newest first
    /// </summary>
    Task<List<ProductReviewResponseDto>> GetReviews(Guid? productId, ReviewStatus? status, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);
}
