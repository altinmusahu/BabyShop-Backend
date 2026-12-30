using System.Text.RegularExpressions;

namespace BabyShop.Application.OrderEmails;

public sealed partial record OrderEmailTexts
{
    private const string DefaultLanguage = "fr";

    /// <summary>
    /// The language the e-mails are written in: the order's, or French if we do not speak it
    /// </summary>
    public static string LanguageFor(string? language) => language is not null && ByLanguage.ContainsKey(language) ? language : DefaultLanguage;

    public static OrderEmailTexts For(string language) => ByLanguage[LanguageFor(language)];

    /// <summary>
    /// Fills in every "{name}" at once, so a value that contains "{…}" itself is left as it is
    /// </summary>
    public static string Fill(string text, params (string Name, string Value)[] values)
        => Placeholder().Replace(text, match => values.FirstOrDefault(v => v.Name == match.Groups[1].Value).Value ?? string.Empty);

    [GeneratedRegex(@"\{(\w+)\}")]
    private static partial Regex Placeholder();
}
