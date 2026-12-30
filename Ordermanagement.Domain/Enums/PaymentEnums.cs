namespace BabyShop.Domain.Enums;

public enum PaymentProvider
{
    Stripe,
    Datatrans,
    Manual,
    Payrexx
}

public enum PaymentMethod
{
    Card,
    Twint,
    PostFinance,
    BankTransfer
}

public enum PaymentStatus
{
    Pending,
    Authorized,
    Captured,
    Failed,
    Cancelled,
    PartiallyRefunded,
    Refunded
}

public enum RefundStatus
{
    Pending,
    Succeeded,
    Failed
}
