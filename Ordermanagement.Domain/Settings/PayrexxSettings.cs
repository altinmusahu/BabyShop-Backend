using System.Text.RegularExpressions;

namespace BabyShop.Domain.Settings;

/// <summary>
/// "Payrexx" section of appsettings, for online payments. ApiKey and WebhookSecret are secret: set them with user-secrets locally
/// and the Payrexx__ApiKey and Payrexx__WebhookSecret environment variables on the server
/// </summary>
public partial class PayrexxSettings
{
    public const string SectionName = "Payrexx";

    /// <summary>
    /// Name of the Payrexx account. Its whole address ("https://name.payrexx.com/") works too
    /// </summary>
    public string? Instance { get; init; }

    /// <summary>
    /// API key of the Payrexx account
    /// </summary>
    public string? ApiKey { get; init; }

    /// <summary>
    /// Signing key of the webhook. Optional: without it signatures are not checked, a webhook is never trusted anyway
    /// </summary>
    public string? WebhookSecret { get; init; }

    /// <summary>
    /// How long the status of a payment page is remembered while the customer's page keeps asking
    /// </summary>
    public double StatusCacheSeconds { get; init; } = 2;

    /// <summary>
    /// Only the account's name, as Payrexx wants it
    /// </summary>
    public string InstanceName => AddressParts().Replace(Instance?.Trim() ?? string.Empty, string.Empty);

    public bool IsConfigured => InstanceName.Length > 0 && !string.IsNullOrWhiteSpace(ApiKey);

    [GeneratedRegex(@"^https?://|(\.payrexx\.com)?(/.*)?$", RegexOptions.IgnoreCase)]
    private static partial Regex AddressParts();
}
