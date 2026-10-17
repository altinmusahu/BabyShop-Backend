using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

/// <summary>
/// Giveaway with a public claim code. Claiming creates a personal voucher
/// </summary>
public class VoucherCampaign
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
    /// Name
    /// </summary>
    public string Name { get; private set; } = null!;

    /// <summary>
    /// Description
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Claim Code
    /// </summary>
    public string? ClaimCode { get; private set; }

    /// <summary>
    /// Voucher Amount
    /// </summary>
    public decimal VoucherAmount { get; private set; }

    /// <summary>
    /// Max Vouchers (null = unlimited)
    /// </summary>
    public int? MaxVouchers { get; private set; }

    /// <summary>
    /// Issued Count
    /// </summary>
    public int IssuedCount { get; private set; }

    /// <summary>
    /// Max Per User
    /// </summary>
    public int MaxPerUser { get; private set; }

    /// <summary>
    /// Required Document Type (e.g. a pregnancy certificate to claim)
    /// </summary>
    public UserDocumentType? RequiredDocumentType { get; private set; }

    /// <summary>
    /// Starts At
    /// </summary>
    public DateTimeOffset StartsAt { get; private set; }

    /// <summary>
    /// Ends At
    /// </summary>
    public DateTimeOffset? EndsAt { get; private set; }

    /// <summary>
    /// Voucher Validity Days
    /// </summary>
    public int? VoucherValidityDays { get; private set; }

    /// <summary>
    /// Is Active
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Row Version (concurrency token, mapped to PostgreSQL xmin)
    /// </summary>
    public uint RowVersion { get; private set; }

    public ICollection<Voucher> Vouchers { get; private set; } = new List<Voucher>();

    private VoucherCampaign() { }

    private VoucherCampaign(string name, string? description, string? claimCode, decimal voucherAmount, int? maxVouchers, int maxPerUser,
        UserDocumentType? requiredDocumentType, DateTimeOffset startsAt, DateTimeOffset? endsAt, int? voucherValidityDays)
    {
        Name = name;
        Description = description;
        ClaimCode = claimCode;
        VoucherAmount = voucherAmount;
        MaxVouchers = maxVouchers;
        MaxPerUser = maxPerUser;
        RequiredDocumentType = requiredDocumentType;
        StartsAt = startsAt;
        EndsAt = endsAt;
        VoucherValidityDays = voucherValidityDays;
        IsActive = true;
    }

    public static VoucherCampaign Create(string name, string? description, string? claimCode, decimal voucherAmount, int? maxVouchers,
        int maxPerUser, UserDocumentType? requiredDocumentType, DateTimeOffset startsAt, DateTimeOffset? endsAt, int? voucherValidityDays)
        => new VoucherCampaign(name, description, claimCode, voucherAmount, maxVouchers, maxPerUser, requiredDocumentType, startsAt, endsAt,
            voucherValidityDays);

    public bool IsRunning(DateTimeOffset now)
        => IsActive && StartsAt <= now && (EndsAt is null || EndsAt > now) && (MaxVouchers is null || IssuedCount < MaxVouchers);

    public void RegisterIssued() => IssuedCount++;
}
