using BabyShop.Domain.Settings;

namespace BabyShop.Application.OrderEmails;

/// <summary>
/// Who sells: printed on the invoice and in every e-mail. Same details as the shop's legal pages
/// </summary>
internal static class Company
{
    public const string Brand = "babyin";
    public const string LegalName = "FRON Sàrl";
    public const string Street = "Route du Tronchet 2";
    public const string Town = "1870 Monthey";
    public const string Email = "info@babyin.shop";
    public const string Phone = "+41 78 605 37 58";
    public const string Website = "babyin.shop";

    private const string Uid = "CHE-233.601.153";

    public static string PhoneLink => $"tel:{Phone.Replace(" ", string.Empty)}";

    /// <summary>
    /// The company number; as a VAT number it ends with the tax's official name (there is none in English)
    /// </summary>
    public static string UidFor(string language, VatStatus vatStatus)
    {
        if (vatStatus != VatStatus.Registered)
            return Uid;

        return language switch
        {
            "de" => $"{Uid} MWST",
            "it" => $"{Uid} IVA",
            _ => $"{Uid} TVA"
        };
    }
}

/// <summary>
/// Brand colours, as in the storefront
/// </summary>
internal static class BrandColors
{
    public const string Encre = "#231a55";
    public const string Muted = "#6b6590";
    public const string Deep = "#5a43e6";
    public const string Soleil = "#ffd23f";
    public const string Sapin = "#1d7550";
    public const string TintSoleil = "#fff4c9";
    public const string TintMenthe = "#e2f7ec";
    public const string TintCoeur = "#ffe6f5";
    public const string Lilas = "#f6f4ff";
    public const string Line = "#ece8f7";
    public const string White = "#ffffff";
}
