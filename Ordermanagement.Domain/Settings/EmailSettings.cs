namespace BabyShop.Domain.Settings;

/// <summary>
/// "Email" section of appsettings
/// </summary>
public class EmailSettings
{
    public const string SectionName = "Email";

    /// <summary>
    /// Sender of every e-mail. Its domain must be verified at the e-mail provider
    /// </summary>
    public string From { get; init; } = "babyin <info@babyin.shop>";

    /// <summary>
    /// How often to look for variants that are back in stock. Not urgent, unlike the e-mails of paid orders
    /// </summary>
    public double StockAlertSeconds { get; init; } = 60;
}
