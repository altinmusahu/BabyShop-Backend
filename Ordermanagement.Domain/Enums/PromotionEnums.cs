namespace BabyShop.Domain.Enums;

public enum VoucherSource
{
    Purchase,
    Campaign,
    StoreCredit,
    Manual
}

public enum VoucherStatus
{
    Active,
    Depleted,
    Expired,
    Cancelled
}

public enum VoucherTransactionType
{
    Issue,
    Redeem,
    Restore,
    Expire
}

public enum DiscountType
{
    Percentage,
    FixedAmount
}
