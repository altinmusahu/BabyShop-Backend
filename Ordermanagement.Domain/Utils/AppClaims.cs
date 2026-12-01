namespace BabyShop.Domain.Utils;

/// <summary>
/// Claim names the API puts in its JWT besides the registered ones
/// </summary>
public static class AppClaims
{
    /// <summary>
    /// The supplier a Staff account works for. Only present on a supplier's account: it limits that account
    /// to its own products, orders, stock, returns and users
    /// </summary>
    public const string SupplierId = "supplier_id";
}
