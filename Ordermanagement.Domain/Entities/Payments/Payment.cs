using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

public class Payment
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
    /// Order Id
    /// </summary>
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; } = null!;

    /// <summary>
    /// Provider
    /// </summary>
    public PaymentProvider Provider { get; private set; }

    /// <summary>
    /// Method
    /// </summary>
    public PaymentMethod Method { get; private set; }

    /// <summary>
    /// Status
    /// </summary>
    public PaymentStatus Status { get; private set; }

    /// <summary>
    /// Amount
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Refunded Amount
    /// </summary>
    public decimal RefundedAmount { get; private set; }

    /// <summary>
    /// Currency
    /// </summary>
    public string Currency { get; private set; } = null!;

    /// <summary>
    /// Payment Id at the provider
    /// </summary>
    public string? ProviderPaymentId { get; private set; }

    /// <summary>
    /// Raw status at the provider
    /// </summary>
    public string? ProviderStatus { get; private set; }

    /// <summary>
    /// Failure Code
    /// </summary>
    public string? FailureCode { get; private set; }

    /// <summary>
    /// Failure Message
    /// </summary>
    public string? FailureMessage { get; private set; }

    /// <summary>
    /// Card Brand
    /// </summary>
    public string? CardBrand { get; private set; }

    /// <summary>
    /// Card Last 4 digits
    /// </summary>
    public string? CardLast4 { get; private set; }

    /// <summary>
    /// Authorized At
    /// </summary>
    public DateTimeOffset? AuthorizedAt { get; private set; }

    /// <summary>
    /// Captured At
    /// </summary>
    public DateTimeOffset? CapturedAt { get; private set; }

    public ICollection<Refund> Refunds { get; private set; } = new List<Refund>();

    private Payment() { }

    private Payment(Guid orderId, PaymentProvider provider, PaymentMethod method, decimal amount, string currency, string? providerPaymentId)
    {
        OrderId = orderId;
        Provider = provider;
        Method = method;
        Amount = amount;
        Currency = currency;
        ProviderPaymentId = providerPaymentId;
        Status = PaymentStatus.Pending;
    }

    public static Payment Create(Guid orderId, PaymentProvider provider, PaymentMethod method, decimal amount, string currency, string? providerPaymentId)
        => new Payment(orderId, provider, method, amount, currency, providerPaymentId);

    public void UpdateStatus(PaymentStatus status, string? providerStatus, string? failureCode, string? failureMessage, string? cardBrand,
        string? cardLast4)
    {
        Status = status;
        ProviderStatus = providerStatus ?? ProviderStatus;
        FailureCode = failureCode;
        FailureMessage = failureMessage;
        CardBrand = cardBrand ?? CardBrand;
        CardLast4 = cardLast4 ?? CardLast4;

        if (status == PaymentStatus.Authorized)
            AuthorizedAt ??= DateTimeOffset.UtcNow;

        if (status == PaymentStatus.Captured)
            CapturedAt ??= DateTimeOffset.UtcNow;
    }

    public void AddRefund(decimal amount)
    {
        if (Status is not (PaymentStatus.Captured or PaymentStatus.PartiallyRefunded))
            throw new BusinessRuleException($"Only a captured payment can be refunded (current status: {Status}).");

        if (amount <= 0 || RefundedAmount + amount > Amount)
            throw new BusinessRuleException($"Refund must be between 0 and {Amount - RefundedAmount}.");

        RefundedAmount += amount;
        Status = RefundedAmount == Amount ? PaymentStatus.Refunded : PaymentStatus.PartiallyRefunded;
    }
}
