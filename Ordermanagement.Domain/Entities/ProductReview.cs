using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

public class ProductReview
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Created At
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Updated At
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; private set; }

    /// <summary>
    /// Product Id
    /// </summary>
    public Guid ProductId { get; private set; }
    public Product Product { get; private set; } = null!;

    /// <summary>
    /// User Id
    /// </summary>
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    /// <summary>
    /// Order Item Id (set when the review is from a verified purchase)
    /// </summary>
    public Guid? OrderItemId { get; private set; }
    public OrderItem? OrderItem { get; private set; }

    /// <summary>
    /// Rating (1-5)
    /// </summary>
    public int Rating { get; private set; }

    /// <summary>
    /// Title
    /// </summary>
    public string? Title { get; private set; }

    /// <summary>
    /// Body
    /// </summary>
    public string? Body { get; private set; }

    /// <summary>
    /// Language
    /// </summary>
    public string Language { get; private set; } = null!;

    /// <summary>
    /// Status
    /// </summary>
    public ReviewStatus Status { get; private set; }

    private ProductReview() { }

    private ProductReview(Guid productId, Guid userId, Guid? orderItemId, int rating, string? title, string? body, string language)
    {
        ProductId = productId;
        UserId = userId;
        OrderItemId = orderItemId;
        Rating = rating;
        Title = title;
        Body = body;
        Language = language;
        Status = ReviewStatus.Pending;
    }

    public static ProductReview Create(Guid productId, Guid userId, Guid? orderItemId, int rating, string? title, string? body, string language)
        => new ProductReview(productId, userId, orderItemId, rating, title, body, language);

    public void SetStatus(ReviewStatus status) => Status = status;
}
