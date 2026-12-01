using System.Security.Claims;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Services;

namespace BabyShop.CommonApi.Authorization;

/// <summary>
/// What a supplier's account (a Staff account with a supplier_id claim) may reach besides its lists: the orders holding its
/// products, and its own products and their stock. The shop team keeps its usual access
/// </summary>
public static class SupplierAccessExtensions
{
    /// <summary>
    /// A supplier's account reaches an Order only when it holds at least one of its products; anyone else as before
    /// (the owner, a guest with the order's id, or the shop team)
    /// </summary>
    public static async Task EnsureCanAccessOrder(this ClaimsPrincipal user, Guid orderId, Guid? orderOwnerId, IOrderService orderService,
        CancellationToken cancellationToken)
    {
        var supplierId = user.GetSupplierId();

        if (supplierId is null)
        {
            user.EnsureCanAccess(orderOwnerId);
            return;
        }

        if (!await orderService.HasSupplierItems(orderId, supplierId.Value, cancellationToken))
            throw new ForbiddenException();
    }

    /// <summary>
    /// A supplier's account changes only its own products
    /// </summary>
    public static async Task EnsureCanChangeProduct(this ClaimsPrincipal user, Guid productId, IProductService productService,
        CancellationToken cancellationToken)
    {
        if (user.GetSupplierId() is null)
            return;

        user.EnsureSupplierAccess(await productService.GetProductSupplierId(productId, cancellationToken));
    }

    /// <summary>
    /// A supplier's account sees and adjusts the stock of its own products only
    /// </summary>
    public static async Task EnsureCanReachVariant(this ClaimsPrincipal user, Guid variantId, IStockService stockService,
        CancellationToken cancellationToken)
    {
        if (user.GetSupplierId() is null)
            return;

        user.EnsureSupplierAccess(await stockService.GetVariantSupplierId(variantId, cancellationToken));
    }
}
