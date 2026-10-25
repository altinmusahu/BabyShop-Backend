using BabyShop.Domain.Entities;

namespace Ordermanagement.Domain.Entities;

public class Brand
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Name
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Slug
    /// </summary>
    public string Slug { get; private set; }

    /// <summary>
    /// Logo Url
    /// </summary>
    public string? LogoUrl { get; private set; }

    /// <summary>
    /// Is Active
    /// </summary>
    public bool IsActive { get; private set; }

    public ICollection<Product> Products { get; private set; } = new List<Product>();

    private Brand() { }

    private Brand(string name, string slug, string? logoUrl)
    {
        Name = name;
        Slug = slug;
        LogoUrl = logoUrl;
        IsActive = true;
    }

    public static Brand Create(string name, string slug, string? logoUrl) =>
        new Brand(name, slug, logoUrl);

    public void Update(string name, string slug, bool isActive)
    {
        Name = name;
        Slug = slug;
        IsActive = isActive;
    }

    public void ChangeLogo(string? logoUrl) => LogoUrl = logoUrl;
}
