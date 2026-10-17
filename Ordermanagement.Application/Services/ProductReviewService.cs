using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class ProductReviewService(IProductReviewRepository repository) : IProductReviewService
{
    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreateReview(Guid productId, CreateProductReviewRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.Rating is < 1 or > 5)
            throw new BusinessRuleException("Rating must be between 1 and 5.");

        if (!await repository.ProductExists(productId, cancellationToken))
            throw new NotFoundException(nameof(Product), productId);

        if (!await repository.UserExists(requestDto.UserId, cancellationToken))
            throw new NotFoundException(nameof(User), requestDto.UserId);

        if (await repository.ReviewExists(productId, requestDto.UserId, cancellationToken))
            throw new BusinessRuleException("This user already reviewed this product.");

        if (requestDto.OrderItemId is not null
            && !await repository.IsPurchaseOf(requestDto.OrderItemId.Value, requestDto.UserId, productId, cancellationToken))
            throw new BusinessRuleException("The order item is not a purchase of this product by this user.");

        var review = ProductReview.Create(productId, requestDto.UserId, requestDto.OrderItemId, requestDto.Rating, requestDto.Title, requestDto.Body,
            requestDto.Language);

        await repository.CreateReview(review, cancellationToken);

        return new CreatedResponseDto(review.Id);
    }

    ///<inheritdoc />
    public Task<List<ProductReviewResponseDto>> GetReviews(Guid? productId, ReviewStatus? status, CancellationToken cancellationToken)
        => repository.GetReviews(productId, status, cancellationToken);

    ///<inheritdoc />
    public async Task ModerateReview(Guid reviewId, ModerateProductReviewRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.Status == ReviewStatus.Pending)
            throw new BusinessRuleException("A review can only be approved or rejected.");

        var review = await repository.GetReviewById(reviewId, cancellationToken)
            ?? throw new NotFoundException(nameof(ProductReview), reviewId);

        review.SetStatus(requestDto.Status);

        await repository.SaveChanges(cancellationToken);
    }
}
