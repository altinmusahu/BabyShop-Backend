namespace BabyShop.Domain.Entities;

/// <summary>
/// Copy of an address taken at checkout, stored inside the Orders table
/// </summary>
public class OrderAddress
{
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
    /// Canton
    /// </summary>
    public string? Canton { get; private set; }

    /// <summary>
    /// Country Code
    /// </summary>
    public string CountryCode { get; private set; } = null!;

    /// <summary>
    /// Phone Number
    /// </summary>
    public string? PhoneNumber { get; private set; }

    private OrderAddress() { }

    private OrderAddress(string firstName, string lastName, string? company, string street, string? houseNumber, string? addressLine2,
        string postalCode, string city, string? canton, string countryCode, string? phoneNumber)
    {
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
    }

    public static OrderAddress Create(string firstName, string lastName, string? company, string street, string? houseNumber, string? addressLine2,
        string postalCode, string city, string? canton, string countryCode, string? phoneNumber)
        => new OrderAddress(firstName, lastName, company, street, houseNumber, addressLine2, postalCode, city, canton, countryCode, phoneNumber);

    public static OrderAddress From(Address address)
        => new OrderAddress(address.FirstName, address.LastName, address.Company, address.Street, address.HouseNumber, address.AddressLine2,
            address.PostalCode, address.City, address.Canton, address.CountryCode, address.PhoneNumber);
}
