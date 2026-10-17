using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

/// <summary>
/// Stored value. Balance goes down on each order and never below 0; every change is a VoucherTransaction
/// </summary>
public class Voucher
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
    /// Code
    /// </summary>
    public string Code { get; private set; } = null!;

    /// <summary>
    /// Owner User Id
    /// </summary>
    public Guid? OwnerUserId { get; private set; }
    public User? OwnerUser { get; private set; }

    /// <summary>
    /// Campaign Id
    /// </summary>
    public Guid? CampaignId { get; private set; }
    public VoucherCampaign? Campaign { get; private set; }

    /// <summary>
    /// Source
    /// </summary>
    public VoucherSource Source { get; private set; }

    /// <summary>
    /// Initial Amount
    /// </summary>
    public decimal InitialAmount { get; private set; }

    /// <summary>
    /// Balance
    /// </summary>
    public decimal Balance { get; private set; }

    /// <summary>
    /// Currency
    /// </summary>
    public string Currency { get; private set; } = null!;

    /// <summary>
    /// Status
    /// </summary>
    public VoucherStatus Status { get; private set; }

    /// <summary>
    /// Expires At
    /// </summary>
    public DateTimeOffset? ExpiresAt { get; private set; }

    /// <summary>
    /// Purchased In Order Id (when the voucher was bought as a gift card)
    /// </summary>
    public Guid? PurchasedInOrderId { get; private set; }
    public Order? PurchasedInOrder { get; private set; }

    /// <summary>
    /// Row Version (concurrency token, mapped to PostgreSQL xmin)
    /// </summary>
    public uint RowVersion { get; private set; }

    public ICollection<VoucherTransaction> Transactions { get; private set; } = new List<VoucherTransaction>();

    private Voucher() { }

    private Voucher(string code, Guid? ownerUserId, Guid? campaignId, VoucherSource source, decimal initialAmount, string currency,
        DateTimeOffset? expiresAt, Guid? purchasedInOrderId)
    {
        Code = code;
        OwnerUserId = ownerUserId;
        CampaignId = campaignId;
        Source = source;
        InitialAmount = initialAmount;
        Balance = initialAmount;
        Currency = currency;
        ExpiresAt = expiresAt;
        PurchasedInOrderId = purchasedInOrderId;
        Status = VoucherStatus.Active;
    }

    public static Voucher Create(string code, Guid? ownerUserId, Guid? campaignId, VoucherSource source, decimal initialAmount, string currency,
        DateTimeOffset? expiresAt, Guid? purchasedInOrderId)
        => new Voucher(code, ownerUserId, campaignId, source, initialAmount, currency, expiresAt, purchasedInOrderId);

    /// <summary>
    /// Takes an amount off the balance and returns the new balance
    /// </summary>
    public decimal Redeem(decimal amount)
    {
        if (Status != VoucherStatus.Active)
            throw new BusinessRuleException($"Voucher is {Status}.");

        if (ExpiresAt is not null && ExpiresAt < DateTimeOffset.UtcNow)
            throw new BusinessRuleException("Voucher has expired.");

        if (amount <= 0 || amount > Balance)
            throw new BusinessRuleException($"Amount must be between 0 and the balance of {Balance}.");

        Balance -= amount;

        if (Balance == 0)
            Status = VoucherStatus.Depleted;

        return Balance;
    }
}
