namespace BabyShop.Domain.Utils;

/// <summary>
/// Values of the "view" filter of the admin stock list (the admin panel is in French)
/// </summary>
public static class StockListViews
{
    /// <summary>
    /// Every variant
    /// </summary>
    public const string All = "tous";

    /// <summary>
    /// Available &lt;= reorder level, sold out included
    /// </summary>
    public const string Low = "bas";

    /// <summary>
    /// Available &lt;= 0
    /// </summary>
    public const string SoldOut = "epuises";

    public static readonly string[] Values = [All, Low, SoldOut];
}
