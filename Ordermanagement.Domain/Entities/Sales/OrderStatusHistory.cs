using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

public class OrderStatusHistory
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Order Id
    /// </summary>
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; } = null!;

    /// <summary>
    /// From Status
    /// </summary>
    public OrderStatus? FromStatus { get; private set; }

    /// <summary>
    /// To Status
    /// </summary>
    public OrderStatus ToStatus { get; private set; }

    /// <summary>
    /// Note
    /// </summary>
    public string? Note { get; private set; }

    /// <summary>
    /// Changed By User Id
    /// </summary>
    public Guid? ChangedByUserId { get; private set; }

    /// <summary>
    /// Created At
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    private OrderStatusHistory() { }

    private OrderStatusHistory(Guid orderId, OrderStatus? fromStatus, OrderStatus toStatus, string? note, Guid? changedByUserId)
    {
        OrderId = orderId;
        FromStatus = fromStatus;
        ToStatus = toStatus;
        Note = note;
        ChangedByUserId = changedByUserId;
    }

    public static OrderStatusHistory Create(Guid orderId, OrderStatus? fromStatus, OrderStatus toStatus, string? note, Guid? changedByUserId)
        => new OrderStatusHistory(orderId, fromStatus, toStatus, note, changedByUserId);
}
