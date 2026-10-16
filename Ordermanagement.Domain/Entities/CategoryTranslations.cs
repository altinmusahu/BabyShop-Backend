namespace Ordermanagement.Domain.Entities;

public class CategoryTranslations
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Category Id
    /// </summary>
    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; }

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

    private CategoryTranslations() { }

    private CategoryTranslations(Category category, string language, string name, string? description, string? metaTitle, string? metaDescription)
    {
        Category = category;
        Language = language;
        Name = name;
        Description = description;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
    }

    public static CategoryTranslations Create(Category category ,string language, string name, string? description, string? metaTitle, string? metaDescription) =>
        new CategoryTranslations(category ,language, name, description, metaTitle, metaDescription);
}