namespace BabyShop.Domain.Enums;

public enum OrderEmailKind
{
    Invoice,
    Thanks
}

public enum OrderEmailStatus
{
    Pending,
    Sent,
    Failed
}

public enum StockAlertStatus
{
    Waiting,
    Sent,
    Failed
}
