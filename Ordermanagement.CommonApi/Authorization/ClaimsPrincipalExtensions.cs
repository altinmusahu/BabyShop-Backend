using System.Security.Claims;
using BabyShop.Domain.Enums;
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
    /// Allows staff, or the user who owns the record. Records without an owner are staff only
    /// </summary>
    public static void EnsureOwnerOrStaff(this ClaimsPrincipal user, Guid? ownerUserId)
    {
        if (user.IsStaff())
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
}
