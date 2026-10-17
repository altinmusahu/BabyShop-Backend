namespace BabyShop.Domain.Enums;

public enum OrderStatus
{
    Pending,
    Placed,
    Processing,
    Completed,
    Cancelled
}

public enum OrderPaymentStatus
{
    Unpaid,
    Authorized,
    Paid,
    PartiallyRefunded,
    Refunded,
    Failed
}

public enum FulfillmentStatus
{
    Unfulfilled,
    PartiallyShipped,
    Shipped,
    Delivered,
    Returned
}

public enum GiftListVisibility
{
    Private,
    LinkOnly,
    Public
}

public enum ReturnStatus
{
    Requested,
    Approved,
    Rejected,
    Received,
    Completed
}

public enum ReturnResolution
{
    Refund,
    StoreCredit,
    Exchange
}

public enum ReturnReason
{
    TooSmall,
    TooLarge,
    Damaged,
    WrongItem,
    NotAsDescribed,
    ChangedMind,
    Other
}
