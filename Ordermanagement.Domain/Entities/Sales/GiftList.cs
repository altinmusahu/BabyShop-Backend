using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

/// <summary>
/// Birth list that friends and family can buy from
/// </summary>
public class GiftList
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
    /// Owner User Id
    /// </summary>
    public Guid OwnerUserId { get; private set; }
    public User OwnerUser { get; private set; } = null!;

    /// <summary>
    /// Title
    /// </summary>
    public string Title { get; private set; } = null!;

    /// <summary>
    /// Message
    /// </summary>
    public string? Message { get; private set; }

    /// <summary>
    /// Share Code (used in the public link)
    /// </summary>
    public string ShareCode { get; private set; } = null!;

    /// <summary>
    /// Event Date
    /// </summary>
    public DateOnly? EventDate { get; private set; }

    /// <summary>
    /// Visibility
    /// </summary>
    public GiftListVisibility Visibility { get; private set; }

    /// <summary>
    /// Shipping Address Id (gifts are shipped here)
    /// </summary>
    public Guid? ShippingAddressId { get; private set; }
    public Address? ShippingAddress { get; private set; }

    /// <summary>
    /// Is Active
    /// </summary>
    public bool IsActive { get; private set; }

    public ICollection<GiftListItem> Items { get; private set; } = new List<GiftListItem>();

    private GiftList() { }

    private GiftList(Guid ownerUserId, string title, string? message, string shareCode, DateOnly? eventDate, GiftListVisibility visibility,
        Guid? shippingAddressId)
    {
        OwnerUserId = ownerUserId;
        Title = title;
        Message = message;
        ShareCode = shareCode;
        EventDate = eventDate;
        Visibility = visibility;
        ShippingAddressId = shippingAddressId;
        IsActive = true;
    }

    public static GiftList Create(Guid ownerUserId, string title, string? message, string shareCode, DateOnly? eventDate,
        GiftListVisibility visibility, Guid? shippingAddressId)
        => new GiftList(ownerUserId, title, message, shareCode, eventDate, visibility, shippingAddressId);
}
