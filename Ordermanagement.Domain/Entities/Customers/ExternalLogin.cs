using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

public class ExternalLogin
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// User Id
    /// </summary>
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    /// <summary>
    /// Provider
    /// </summary>
    public ExternalLoginProvider Provider { get; private set; }

    /// <summary>
    /// User key at the provider
    /// </summary>
    public string ProviderKey { get; private set; } = null!;

    /// <summary>
    /// Created At
    /// </summary>
    public DateTimeOffset CreatedAt { get; private set; }

    private ExternalLogin() { }

    private ExternalLogin(Guid userId, ExternalLoginProvider provider, string providerKey)
    {
        UserId = userId;
        Provider = provider;
        ProviderKey = providerKey;
    }

    public static ExternalLogin Create(Guid userId, ExternalLoginProvider provider, string providerKey)
        => new ExternalLogin(userId, provider, providerKey);
}
