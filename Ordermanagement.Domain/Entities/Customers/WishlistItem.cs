namespace BabyShop.Domain.Entities;

public class WishlistItem
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// User Id
    /// </summary>
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    /// <summary>
    /// Product Id
    /// </summary>
    public Guid ProductId { get; private set; }
    public Product Product { get; private set; } = null!;

    /// <summary>
    /// Created At
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    private WishlistItem() { }

    private WishlistItem(Guid userId, Guid productId)
    {
        UserId = userId;
        ProductId = productId;
    }

    public static WishlistItem Create(Guid userId, Guid productId) => new WishlistItem(userId, productId);
}
