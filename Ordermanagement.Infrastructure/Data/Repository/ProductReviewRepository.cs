using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class ProductReviewRepository(BabyShopDbContext context) : IProductReviewRepository
{
    ///<inheritdoc />
    public async Task CreateReview(ProductReview review, CancellationToken cancellationToken)
    {
        await context.ProductReviews.AddAsync(review, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<bool> ReviewExists(Guid productId, Guid userId, CancellationToken cancellationToken)
        => context.ProductReviews.AnyAsync(r => r.ProductId == productId && r.UserId == userId, cancellationToken);

    ///<inheritdoc />
    public Task<bool> ProductExists(Guid productId, CancellationToken cancellationToken)
        => context.Products.AnyAsync(p => p.Id == productId, cancellationToken);

    ///<inheritdoc />
    public Task<bool> UserExists(Guid userId, CancellationToken cancellationToken)
        => context.Users.AnyAsync(u => u.Id == userId && !u.IsDeleted, cancellationToken);

    ///<inheritdoc />
    public Task<bool> IsPurchaseOf(Guid orderItemId, Guid userId, Guid productId, CancellationToken cancellationToken)
        => context.OrderItems.AnyAsync(i => i.Id == orderItemId
            && i.Order.UserId == userId
            && i.ProductVariant != null
            && i.ProductVariant.ProductId == productId, cancellationToken);

    ///<inheritdoc />
    public Task<ProductReview?> GetReviewById(Guid reviewId, CancellationToken cancellationToken)
        => context.ProductReviews.FirstOrDefaultAsync(r => r.Id == reviewId, cancellationToken);

    ///<inheritdoc />
    public Task<List<ProductReviewResponseDto>> GetReviews(Guid? productId, ReviewStatus? status, CancellationToken cancellationToken)
    {
        var query = context.ProductReviews.AsNoTracking();

        if (productId is not null)
            query = query.Where(r => r.ProductId == productId);

        if (status is not null)
            query = query.Where(r => r.Status == status);

        // Only the first name and the initial of the last name are shown publicly
        return query
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ProductReviewResponseDto(r.Id, r.ProductId, r.UserId, r.User.FirstName + " " + r.User.LastName.Substring(0, 1) + ".",
                r.Rating, r.Title, r.Body, r.Language, r.Status, r.OrderItemId != null, r.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
