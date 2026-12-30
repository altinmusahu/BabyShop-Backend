namespace BabyShop.Domain.Settings;

/// <summary>
/// "Resend" section of appsettings, for sending e-mails. ApiKey is secret: set it with user-secrets locally and the
/// Resend__ApiKey environment variable on the server
/// </summary>
public class ResendSettings
{
    public const string SectionName = "Resend";

    /// <summary>
    /// API key. Without it e-mails stay in the database and are sent once it is set
    /// </summary>
    public string? ApiKey { get; init; }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey);
}
