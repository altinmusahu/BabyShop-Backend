namespace BabyShop.Domain.Entities;

public class ProductTranslations
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Product Id
    /// </summary>
    public Guid ProductId { get; private set; }
    public Product Product { get; private set; }

    /// <summary>
    /// Language
    /// </summary>
    public string Language { get; private set; }

    /// <summary>
    /// Category Name
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Description
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Meta Title
    /// </summary>
    public string? MetaTitle { get; private set; }

    /// <summary>
    /// Meta Description
    /// </summary>
    public string? MetaDescription { get; private set; }

    private ProductTranslations() { }

    private ProductTranslations(Guid productId, string language, string name, string? description, string? metaTitle, string? metaDescription)
    {
        ProductId = productId;
        Language = language;
        Name = name;
        Description = description;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
    }

    public static ProductTranslations Create(Guid productId, string language, string name, string? description, string? metaTitle, string? metaDescription)
        => new ProductTranslations(productId, language, name, description, metaTitle, metaDescription);

    public void Update(string name, string? description, string? metaTitle, string? metaDescription)
    {
        Name = name;
        Description = description;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
    }
}