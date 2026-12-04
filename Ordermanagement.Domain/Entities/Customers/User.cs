using BabyShop.Domain.Enums;

namespace BabyShop.Domain.Entities;

public class User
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
    /// Email
    /// </summary>
    public string Email { get; private set; } = null!;

    /// <summary>
    /// Normalized Email (upper case, used for lookups)
    /// </summary>
    public string NormalizedEmail { get; private set; } = null!;

    /// <summary>
    /// Email Confirmed
    /// </summary>
    public bool EmailConfirmed { get; private set; }

    /// <summary>
    /// Password Hash (null for external logins only)
    /// </summary>
    public string? PasswordHash { get; private set; }

    /// <summary>
    /// First Name
    /// </summary>
    public string FirstName { get; private set; } = null!;

    /// <summary>
    /// Last Name
    /// </summary>
    public string LastName { get; private set; } = null!;

    /// <summary>
    /// Phone Number
    /// </summary>
    public string? PhoneNumber { get; private set; }

    /// <summary>
    /// Preferred Language
    /// </summary>
    public string PreferredLanguage { get; private set; } = null!;

    /// <summary>
    /// Role
    /// </summary>
    public UserRole Role { get; private set; }

    /// <summary>
    /// Status
    /// </summary>
    public UserStatus Status { get; private set; }

    /// <summary>
    /// Marketing Consent
    /// </summary>
    public bool MarketingConsent { get; private set; }

    /// <summary>
    /// Marketing Consent At
    /// </summary>
    public DateTimeOffset? MarketingConsentAt { get; private set; }

    /// <summary>
    /// Last Login At
    /// </summary>
    public DateTimeOffset? LastLoginAt { get; private set; }

    /// <summary>
    /// Customer Id at the payment provider
    /// </summary>
    public string? PaymentProviderCustomerId { get; private set; }

    /// <summary>
    /// Is Deleted
    /// </summary>
    public bool IsDeleted { get; private set; }

    /// <summary>
    /// Deleted At
    /// </summary>
    public DateTimeOffset? DeletedAt { get; private set; }

    /// <summary>
    /// Supplier Id
    /// </summary>
    public Guid? SupplierId { get; private set; }
    public Supplier Supplier {  get; private set; }

    public ICollection<Address> Addresses { get; private set; } = new List<Address>();

    public ICollection<UserDocument> Documents { get; private set; } = new List<UserDocument>();

    public ICollection<ChildProfile> ChildProfiles { get; private set; } = new List<ChildProfile>();

    public ICollection<ExternalLogin> ExternalLogins { get; private set; } = new List<ExternalLogin>();

    public ICollection<WishlistItem> WishlistItems { get; private set; } = new List<WishlistItem>();

    private User() { }

    private User(string email, string? passwordHash, string firstName, string lastName, string? phoneNumber, string preferredLanguage, bool marketingConsent)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTimeOffset.UtcNow;
        Email = email;
        NormalizedEmail = email.Trim().ToUpperInvariant();
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        PreferredLanguage = preferredLanguage;
        Status = UserStatus.Active;
        MarketingConsent = marketingConsent;
        MarketingConsentAt = marketingConsent ? DateTimeOffset.UtcNow : null;
    }

    public static User Create(string email, string? passwordHash, string firstName, string lastName, string? phoneNumber, string preferredLanguage, bool marketingConsent)
        => new User(email, passwordHash, firstName, lastName, phoneNumber, preferredLanguage, marketingConsent);

    public void RecordLogin() => LastLoginAt = DateTimeOffset.UtcNow;
    public void ChangeRole(UserRole role) => Role = role;
    public void SetRole(UserRole role) => Role = role;
    public void SetSupplierId(Guid supplierId) => SupplierId = supplierId;
    public void SetPasswordHash(string passwordHash) => PasswordHash = passwordHash;
    public void ConfirmEmail() => EmailConfirmed = true;

    /// <summary>
    /// Lets the User sign in with an external provider (Google, Apple) from now on
    /// </summary>
    public void LinkExternalLogin(ExternalLoginProvider provider, string providerKey)
        => ExternalLogins.Add(ExternalLogin.Create(Id, provider, providerKey));
}