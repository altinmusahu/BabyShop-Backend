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
}
