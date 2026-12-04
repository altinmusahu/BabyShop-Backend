namespace BabyShop.Domain.Settings;

/// <summary>
/// "Google" section of appsettings, for "Sign in with Google". The client id is public (the shop's page shows it too),
/// so it can stay in appsettings or be set with the Google__ClientId environment variable
/// </summary>
public class GoogleSettings
{
    public const string SectionName = "Google";

    /// <summary>
    /// OAuth client id of the shop ("....apps.googleusercontent.com"), from the Google Cloud console.
    /// Google ID tokens are only accepted when they were issued for this client
    /// </summary>
    public string ClientId { get; init; } = string.Empty;
}
