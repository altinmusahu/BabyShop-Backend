using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BabyShop.Domain.Utils.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;

namespace BabyShop.CommonApi.Webhooks;

/// <summary>
/// Reads Payrexx's notifications: JSON or a form, depending on the settings of the Payrexx account
/// </summary>
public static class PayrexxWebhook
{
    public const string SignatureHeader = "X-Webhook-Signature";

    private const int MaxBodyBytes = 256 * 1024;

    /// <summary>
    /// The Order a notification is about, or null if it is about something else in the same Payrexx account
    /// </summary>
    /// <param name="secret">With a signing key, a wrong or missing signature is refused (401)</param>
    public static async Task<Guid?> ReadOrderId(HttpRequest request, string? secret, CancellationToken cancellationToken)
    {
        var body = await ReadBody(request, cancellationToken);

        if (!string.IsNullOrWhiteSpace(secret) && !IsSigned(body, secret.Trim(), request.Headers[SignatureHeader].ToString()))
            throw new UnauthorizedException("Invalid webhook signature.");

        var reference = request.ContentType?.Contains("x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase) == true
            ? ReadFormReference(body)
            : ReadJsonReference(body);

        return Guid.TryParseExact(reference, "D", out var orderId) ? orderId : null;
    }

    /// <summary>
    /// The signature covers the bytes as they were sent, so they are read before anything interprets them
    /// </summary>
    private static async Task<byte[]> ReadBody(HttpRequest request, CancellationToken cancellationToken)
    {
        using var body = new MemoryStream();
        var buffer = new byte[16 * 1024];
        int read;

        while ((read = await request.Body.ReadAsync(buffer, cancellationToken)) > 0)
        {
            if (body.Length + read > MaxBodyBytes)
                throw new BadHttpRequestException("The body is too large.", StatusCodes.Status413PayloadTooLarge);

            body.Write(buffer, 0, read);
        }

        return body.ToArray();
    }

    private static bool IsSigned(byte[] body, string secret, string signature)
    {
        var expected = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), body);

        try
        {
            return CryptographicOperations.FixedTimeEquals(Convert.FromHexString(signature.Trim()), expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static string? ReadFormReference(byte[] body)
    {
        var form = QueryHelpers.ParseQuery(Encoding.UTF8.GetString(body));

        return new[] { "transaction[referenceId]", "transaction[invoice][referenceId]" }
            .Select(name => form.TryGetValue(name, out var value) ? value.ToString() : null)
            .FirstOrDefault(value => !string.IsNullOrEmpty(value));
    }

    private static string? ReadJsonReference(byte[] body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);

            return Property(document.RootElement, "transaction") is { } transaction
                ? Text(transaction, "referenceId") ?? (Property(transaction, "invoice") is { } invoice ? Text(invoice, "referenceId") : null)
                : null;
        }
        catch (JsonException exception)
        {
            throw new BadHttpRequestException("The body is not valid JSON.", exception);
        }
    }

    private static JsonElement? Property(JsonElement element, string name)
        => element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) ? value : null;

    private static string? Text(JsonElement element, string name)
        => Property(element, name) is { ValueKind: JsonValueKind.String } value && value.GetString() is { Length: > 0 } text ? text : null;
}
