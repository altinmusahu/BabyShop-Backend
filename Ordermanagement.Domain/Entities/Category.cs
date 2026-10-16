using BabyShop.Domain.Entities;

namespace Ordermanagement.Domain.Entities;

public class Category
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Sort Order
    /// </summary>
    public int SortOrder { get; private set; }

    /// <summary>
    /// Is Active
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// File Url
    /// </summary>
    public string? FileUrl { get; private set; }

    public ICollection<CategoryTranslations> CategoryTranslations { get; private set; } = new List<CategoryTranslations>();

    public ICollection<Product> Products { get; private set; } = new List<Product>();

    private Category() { }

    private Category(int sortOrder, string? fileUrl)
    {
        SortOrder = sortOrder;
        IsActive = true;
        FileUrl = fileUrl;
    }

    public static Category Create(int sortOrder, string? fileUrl) => new Category(sortOrder, fileUrl);
}