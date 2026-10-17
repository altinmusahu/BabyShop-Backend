namespace BabyShop.Domain.Settings;

/// <summary>
/// "Jwt" section of appsettings. Key is secret: set it with user-secrets locally and the Jwt__Key environment variable on the server
/// </summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    /// <summary>
    /// Who issues the tokens (this API)
    /// </summary>
    public string Issuer { get; init; } = null!;

    /// <summary>
    /// Who the tokens are for (the shop and admin frontends)
    /// </summary>
    public string Audience { get; init; } = null!;

    /// <summary>
    /// Signing key, at least 32 characters
    /// </summary>
    public string Key { get; init; } = null!;

    /// <summary>
    /// How long a token is valid
    /// </summary>
    public int ExpiryMinutes { get; init; } = 60;
}
