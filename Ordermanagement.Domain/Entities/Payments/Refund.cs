using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

public class Refund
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
    /// Payment Id
    /// </summary>
    public Guid PaymentId { get; private set; }
    public Payment Payment { get; private set; } = null!;

    /// <summary>
    /// Return Request Id
    /// </summary>
    public Guid? ReturnRequestId { get; private set; }
    public ReturnRequest? ReturnRequest { get; private set; }

    /// <summary>
    /// Amount
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Reason
    /// </summary>
    public string? Reason { get; private set; }

    /// <summary>
    /// Status
    /// </summary>
    public RefundStatus Status { get; private set; }

    /// <summary>
    /// Refund Id at the provider
    /// </summary>
    public string? ProviderRefundId { get; private set; }

    /// <summary>
    /// Processed At
    /// </summary>
    public DateTimeOffset? ProcessedAt { get; private set; }

    /// <summary>
    /// Created By User Id
    /// </summary>
    public Guid? CreatedByUserId { get; private set; }

    private Refund() { }

    private Refund(Guid paymentId, Guid? returnRequestId, decimal amount, string? reason, Guid? createdByUserId)
    {
        PaymentId = paymentId;
        ReturnRequestId = returnRequestId;
        Amount = amount;
        Reason = reason;
        CreatedByUserId = createdByUserId;
        Status = RefundStatus.Pending;
    }

    public static Refund Create(Guid paymentId, Guid? returnRequestId, decimal amount, string? reason, Guid? createdByUserId)
        => new Refund(paymentId, returnRequestId, amount, reason, createdByUserId);
}
