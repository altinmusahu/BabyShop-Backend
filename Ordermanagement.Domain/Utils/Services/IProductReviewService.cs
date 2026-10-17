using BabyShop.Domain.Enums;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IProductReviewService
{
    /// <summary>
    /// Creates a Review for a Product (pending until moderated)
    /// </summary>
    Task<CreatedResponseDto> CreateReview(Guid productId, CreateProductReviewRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets Reviews, filtered by Product and/or Status
    /// </summary>
    Task<List<ProductReviewResponseDto>> GetReviews(Guid? productId, ReviewStatus? status, CancellationToken cancellationToken);

    /// <summary>
    /// Approves or rejects a Review
    /// </summary>
    Task ModerateReview(Guid reviewId, ModerateProductReviewRequestDto requestDto, CancellationToken cancellationToken);
}
