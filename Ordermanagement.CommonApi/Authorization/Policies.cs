namespace BabyShop.CommonApi.Authorization;

/// <summary>
/// Authorization policy names. Endpoints without a policy only need a logged in user (see the fallback policy)
/// </summary>
public static class Policies
{
    /// <summary>
    /// Back office: Staff or Admin
    /// </summary>
    public const string Staff = nameof(Staff);

    /// <summary>
    /// Admin only (e.g. changing user roles)
    /// </summary>
    public const string Admin = nameof(Admin);

    /// <summary>
    /// The shop's own team: Staff or Admin, but not a supplier's account (a Staff account with a supplier_id claim).
    /// For everything a supplier must not see or change: customers, suppliers, coupons, the shared catalogue…
    /// </summary>
    public const string ShopTeam = nameof(ShopTeam);
}
