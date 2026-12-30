namespace BabyShop.Domain.Settings;

/// <summary>
/// "Shop" section of appsettings: the storefront this API belongs to
/// </summary>
public class ShopSettings
{
    public const string SectionName = "Shop";

    /// <summary>
    /// Address of the storefront, for links in e-mails
    /// </summary>
    public string Url { get; init; } = "https://babyin.shop";

    /// <summary>
    /// Where customers may be sent back to after paying, separated by commas
    /// </summary>
    public string AllowedReturnOrigins { get; init; } = "https://babyin.shop";

    /// <summary>
    /// How VAT is printed on invoices
    /// </summary>
    public VatStatus VatStatus { get; init; } = VatStatus.NotRegistered;

    public IReadOnlyList<string> ReturnOrigins => AllowedReturnOrigins
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Select(origin => origin.TrimEnd('/'))
        .ToList();
}

public enum VatStatus
{
    /// <summary>
    /// VAT lines, and the company number without a suffix
    /// </summary>
    Unconfirmed,

    /// <summary>
    /// VAT lines, and the company number as a VAT number (TVA, MWST, IVA)
    /// </summary>
    Registered,

    /// <summary>
    /// No mention of VAT
    /// </summary>
    NotRegistered
}
