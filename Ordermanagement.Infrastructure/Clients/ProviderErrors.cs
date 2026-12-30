using System.Text.Json;
using System.Text.RegularExpressions;

namespace BabyShop.Infrastructure.Clients;

/// <summary>
/// Makes error answers of other services fit for our log
/// </summary>
internal static partial class ProviderErrors
{
    private const int MaxLength = 300;

    /// <summary>
    /// The "message" of a JSON error, without e-mail addresses (a provider may repeat what we sent). Null if there is none
    /// </summary>
    public static string? ReadMessage(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);

            return document.RootElement.ValueKind == JsonValueKind.Object ? Clean(document.RootElement.ReadString("message")) : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static string? Clean(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        text = EmailAddress().Replace(text, "[e-mail]");

        return text.Length <= MaxLength ? text : text[..MaxLength];
    }

    /// <summary>
    /// A text property, or null if it is missing or not a text
    /// </summary>
    public static string? ReadString(this JsonElement element, string name)
        => element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    [GeneratedRegex(@"[^\s@<>""'`]+@[^\s@<>""'`]+")]
    private static partial Regex EmailAddress();
}
