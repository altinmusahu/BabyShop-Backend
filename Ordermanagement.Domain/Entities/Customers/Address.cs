namespace BabyShop.Domain.Entities;

public class Address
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
    /// User Id
    /// </summary>
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    /// <summary>
    /// Label (e.g. Home, Work)
    /// </summary>
    public string? Label { get; private set; }

    /// <summary>
    /// First Name
    /// </summary>
    public string FirstName { get; private set; } = null!;

    /// <summary>
    /// Last Name
    /// </summary>
    public string LastName { get; private set; } = null!;

    /// <summary>
    /// Company
    /// </summary>
    public string? Company { get; private set; }

    /// <summary>
    /// Street
    /// </summary>
    public string Street { get; private set; } = null!;

    /// <summary>
    /// House Number
    /// </summary>
    public string? HouseNumber { get; private set; }

    /// <summary>
    /// Address Line 2
    /// </summary>
    public string? AddressLine2 { get; private set; }

    /// <summary>
    /// Postal Code
    /// </summary>
    public string PostalCode { get; private set; } = null!;

    /// <summary>
    /// City
    /// </summary>
    public string City { get; private set; } = null!;

    /// <summary>
    /// Canton (e.g. ZH, GE)
    /// </summary>
    public string? Canton { get; private set; }

    /// <summary>
    /// Country Code (ISO 3166-1 alpha-2)
    /// </summary>
    public string CountryCode { get; private set; } = null!;

    /// <summary>
    /// Phone Number
    /// </summary>
    public string? PhoneNumber { get; private set; }

    /// <summary>
    /// Is Default Shipping
    /// </summary>
    public bool IsDefaultShipping { get; private set; }

    /// <summary>
    /// Is Default Billing
    /// </summary>
    public bool IsDefaultBilling { get; private set; }

    private Address() { }

    private Address(Guid userId, string? label, string firstName, string lastName, string? company, string street, string? houseNumber,
        string? addressLine2, string postalCode, string city, string? canton, string countryCode, string? phoneNumber,
        bool isDefaultShipping, bool isDefaultBilling)
    {
        UserId = userId;
        Label = label;
        FirstName = firstName;
        LastName = lastName;
        Company = company;
        Street = street;
        HouseNumber = houseNumber;
        AddressLine2 = addressLine2;
        PostalCode = postalCode;
        City = city;
        Canton = canton;
        CountryCode = countryCode;
        PhoneNumber = phoneNumber;
        IsDefaultShipping = isDefaultShipping;
        IsDefaultBilling = isDefaultBilling;
    }

    public static Address Create(Guid userId, string? label, string firstName, string lastName, string? company, string street, string? houseNumber,
        string? addressLine2, string postalCode, string city, string? canton, string countryCode, string? phoneNumber,
        bool isDefaultShipping, bool isDefaultBilling)
        => new Address(userId, label, firstName, lastName, company, street, houseNumber, addressLine2, postalCode, city, canton, countryCode,
            phoneNumber, isDefaultShipping, isDefaultBilling);
}
