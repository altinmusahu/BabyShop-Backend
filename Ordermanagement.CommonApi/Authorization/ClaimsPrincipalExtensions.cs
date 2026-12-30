using System.Security.Claims;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils;
using BabyShop.Domain.Utils.Exceptions;
using Microsoft.IdentityModel.JsonWebTokens;

namespace BabyShop.CommonApi.Authorization;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Id of the logged in user, or null for guests
    /// </summary>
    public static Guid? GetUserId(this ClaimsPrincipal user)
        => Guid.TryParse(user.FindFirstValue(JwtRegisteredClaimNames.Sub), out var userId) ? userId : null;

    /// <summary>
    /// Id of the logged in user; throws 401 for guests
    /// </summary>
    public static Guid GetRequiredUserId(this ClaimsPrincipal user)
        => user.GetUserId() ?? throw new UnauthorizedException("You need to be logged in.");

    public static bool IsStaff(this ClaimsPrincipal user)
        => user.IsInRole(nameof(UserRole.Staff)) || user.IsInRole(nameof(UserRole.Admin));

    /// <summary>
    /// The shop's own team: Staff or Admin without a supplier (see Policies.ShopTeam)
    /// </summary>
    public static bool IsShopTeam(this ClaimsPrincipal user)
        => user.IsStaff() && user.GetSupplierId() is null;

    /// <summary>
    /// The supplier of a supplier's account (from its token), or null for the shop team and customers
    /// </summary>
    public static Guid? GetSupplierId(this ClaimsPrincipal user)
        => Guid.TryParse(user.FindFirstValue(AppClaims.SupplierId), out var supplierId) ? supplierId : null;

    /// <summary>
    /// The supplier a list is limited to. A supplier's account must ask for its own supplier (403 for none or
    /// another one); the shop team may ask for any supplier, or none for everything
    /// </summary>
    public static Guid? ResolveSupplierScope(this ClaimsPrincipal user, Guid? requestedSupplierId)
    {
        var ownSupplierId = user.GetSupplierId();

        if (ownSupplierId is null)
            return requestedSupplierId;

        if (requestedSupplierId != ownSupplierId)
            throw new ForbiddenException("This account can only see its own supplier's data.");

        return ownSupplierId;
    }

    /// <summary>
    /// A supplier's account may only touch records of its own supplier; the shop team touches everything
    /// </summary>
    public static void EnsureSupplierAccess(this ClaimsPrincipal user, Guid? recordSupplierId)
    {
        var ownSupplierId = user.GetSupplierId();

        if (ownSupplierId is not null && ownSupplierId != recordSupplierId)
            throw new ForbiddenException();
    }

    /// <summary>
    /// Allows the shop team, or the user who owns the record. Records without an owner are shop team only.
    /// A supplier's account is not let in: customers' records are not its business
    /// </summary>
    public static void EnsureOwnerOrStaff(this ClaimsPrincipal user, Guid? ownerUserId)
    {
        if (user.IsShopTeam())
            return;

        if (ownerUserId is null || ownerUserId != user.GetUserId())
            throw new ForbiddenException();
    }

    /// <summary>
    /// Guest records (carts, orders without an owner) are open to whoever has their id;
    /// records of a member only to that member or staff
    /// </summary>
    public static void EnsureCanAccess(this ClaimsPrincipal user, Guid? ownerUserId)
    {
        if (ownerUserId is null)
            return;

        user.EnsureOwnerOrStaff(ownerUserId);
    }

    /// <summary>
    /// Paying: a guest order is open to whoever has its id; a member's order only to that member or an administrator
    /// </summary>
    public static void EnsureCanPay(this ClaimsPrincipal user, Guid? ownerUserId)
    {
        if (ownerUserId is null || user.IsInRole(nameof(UserRole.Admin)))
            return;

        if (user.GetRequiredUserId() != ownerUserId)
            throw new ForbiddenException();
    }
}
