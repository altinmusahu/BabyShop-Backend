using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

/// <summary>
/// Append-only ledger. Amount is signed: + Issue/Restore, - Redeem/Expire
/// </summary>
public class VoucherTransaction
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Voucher Id
    /// </summary>
    public Guid VoucherId { get; private set; }
    public Voucher Voucher { get; private set; } = null!;

    /// <summary>
    /// Type
    /// </summary>
    public VoucherTransactionType Type { get; private set; }

    /// <summary>
    /// Amount (signed)
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Balance After
    /// </summary>
    public decimal BalanceAfter { get; private set; }

    /// <summary>
    /// Order Id
    /// </summary>
    public Guid? OrderId { get; private set; }
    public Order? Order { get; private set; }

    /// <summary>
    /// Note
    /// </summary>
    public string? Note { get; private set; }

    /// <summary>
    /// Created By User Id
    /// </summary>
    public Guid? CreatedByUserId { get; private set; }

    /// <summary>
    /// Created At
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    private VoucherTransaction() { }

    private VoucherTransaction(Guid voucherId, VoucherTransactionType type, decimal amount, decimal balanceAfter, Guid? orderId, string? note,
        Guid? createdByUserId)
    {
        VoucherId = voucherId;
        Type = type;
        Amount = amount;
        BalanceAfter = balanceAfter;
        OrderId = orderId;
        Note = note;
        CreatedByUserId = createdByUserId;
    }

    public static VoucherTransaction Create(Guid voucherId, VoucherTransactionType type, decimal amount, decimal balanceAfter, Guid? orderId,
        string? note, Guid? createdByUserId)
        => new VoucherTransaction(voucherId, type, amount, balanceAfter, orderId, note, createdByUserId);
}
