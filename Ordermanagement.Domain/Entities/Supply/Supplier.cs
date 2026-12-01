namespace BabyShop.Domain.Entities;

public class Supplier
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
    /// Contact Name
    /// </summary>
    public string? ContactName { get; private set; }

    /// <summary>
    /// Email
    /// </summary>
    public string? Email { get; private set; }

    /// <summary>
    /// Phone Number
    /// </summary>
    public string? PhoneNumber { get; private set; }

    /// <summary>
    /// Website
    /// </summary>
    public string? Website { get; private set; }

    /// <summary>
    /// Vat Number
    /// </summary>
    public string? VatNumber { get; private set; }

    /// <summary>
    /// Street
    /// </summary>
    public string? Street { get; private set; }

    /// <summary>
    /// Postal Code
    /// </summary>
    public string? PostalCode { get; private set; }

    /// <summary>
    /// City
    /// </summary>
    public string? City { get; private set; }

    /// <summary>
    /// Country Code
    /// </summary>
    public string CountryCode { get; private set; } = null!;

    /// <summary>
    /// Currency
    /// </summary>
    public string Currency { get; private set; } = null!;

    /// <summary>
    /// Payment Terms Days
    /// </summary>
    public int PaymentTermsDays { get; private set; }

    /// <summary>
    /// Default Lead Time Days
    /// </summary>
    public int? DefaultLeadTimeDays { get; private set; }

    /// <summary>
    /// Notes
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Is Active
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Is Deleted
    /// </summary>
    public bool IsDeleted { get; private set; }

    /// <summary>
    /// Deleted At
    /// </summary>
    public DateTimeOffset? DeletedAt { get; private set; }

    public ICollection<SupplierProduct> SupplierProducts { get; private set; } = new List<SupplierProduct>();

    public ICollection<PurchaseOrder> PurchaseOrders { get; private set; } = new List<PurchaseOrder>();

    public ICollection<User> Users {  get; private set; } = new List<User>();

    public ICollection<Product> Products { get; private set; } = new List<Product>();

    private Supplier() { }

    private Supplier(string name, string? contactName, string? email, string? phoneNumber, string? website, string? vatNumber, string? street,
        string? postalCode, string? city, string countryCode, string currency, int paymentTermsDays, int? defaultLeadTimeDays, string? notes)
    {
        Name = name;
        ContactName = contactName;
        Email = email;
        PhoneNumber = phoneNumber;
        Website = website;
        VatNumber = vatNumber;
        Street = street;
        PostalCode = postalCode;
        City = city;
        CountryCode = countryCode;
        Currency = currency;
        PaymentTermsDays = paymentTermsDays;
        DefaultLeadTimeDays = defaultLeadTimeDays;
        Notes = notes;
        IsActive = true;
    }

    public static Supplier Create(string name, string? contactName, string? email, string? phoneNumber, string? website, string? vatNumber, string? street,
        string? postalCode, string? city, string countryCode, string currency, int paymentTermsDays, int? defaultLeadTimeDays, string? notes)
        => new Supplier(name, contactName, email, phoneNumber, website, vatNumber, street, postalCode, city, countryCode, currency,
            paymentTermsDays, defaultLeadTimeDays, notes);
}
