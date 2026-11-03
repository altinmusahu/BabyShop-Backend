namespace BabyShop.Infrastructure.Data;

/// <summary>
/// Builds patterns for EF.Functions.ILike searches
/// </summary>
internal static class LikePattern
{
    public const string EscapeCharacter = "\\";

    /// <summary>
    /// "%term%" with % and _ in the term escaped, so they match literally instead of as wildcards
    /// </summary>
    public static string Contains(string term)
        => "%" + term.Replace(EscapeCharacter, EscapeCharacter + EscapeCharacter)
            .Replace("%", EscapeCharacter + "%")
            .Replace("_", EscapeCharacter + "_") + "%";
}
