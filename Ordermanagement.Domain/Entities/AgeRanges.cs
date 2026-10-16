namespace BabyShop.Domain.Entities;

public class AgeRanges
{
    /// <summary>
    /// Primary Key
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Code
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// Label
    /// </summary>
    public string? Label { get; private set; }

    /// <summary>
    /// Minimum months
    /// </summary>
    public int MinMonths { get; private set; }

    /// <summary>
    /// Max Months
    /// </summary>
    public int MaxMonths { get; private set; }

    /// <summary>
    /// Size Label
    /// </summary>
    public string? SizeLabel { get; private set; }

    /// <summary>
    /// Order Sort
    /// </summary>
    public int SortOrder { get; private set; }

    public ICollection<ProductVariant> ProductVariants { get; private set; } = new List<ProductVariant>();

    private AgeRanges() { }

    private AgeRanges(string code, string? label, int minMonths, int maxMonths, string? sizeLabel, int sortOrder)
    {
        Code = code;
        Label = label;
        MinMonths = minMonths;
        MaxMonths = maxMonths;
        SizeLabel = sizeLabel;
        SortOrder = sortOrder;
    }

    public static AgeRanges Create(string code, string? label, int minMonths, int maxMonths, string? sizeLabel, int sortOrder) =>
        new AgeRanges(code, label, minMonths, maxMonths, sizeLabel, sortOrder);
}