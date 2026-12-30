using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BabyShop.Infrastructure.Clients;

/// <summary>
/// Payrexx REST API (https://developers.payrexx.com)
/// </summary>
public class PayrexxClient(HttpClient httpClient, IOptions<PayrexxSettings> options, IMemoryCache cache, ILogger<PayrexxClient> logger)
    : IPayrexxClient
{
    public const string BaseUrl = "https://api.payrexx.com/v1.19/";
    public const string ApiKeyHeader = "X-API-KEY";

    private const string MethodsCacheKey = "payrexx:methods";

    private static readonly TimeSpan MethodsLifetime = TimeSpan.FromMinutes(10);
    private static readonly TimeZoneInfo SwissTime = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly PayrexxSettings settings = options.Value;

    ///<inheritdoc />
    public bool IsConfigured => settings.IsConfigured;

    ///<inheritdoc />
    public async Task<PayrexxGateway> CreateGateway(CreatePayrexxGateway request, CancellationToken cancellationToken)
    {
        var body = new
        {
            request.Amount,
            request.Currency,
            request.ReferenceId,
            request.Purpose,
            request.Language,
            Validity = request.ValidityMinutes,
            SkipResultPage = true,
            SuccessRedirectUrl = request.SuccessUrl,
            FailedRedirectUrl = request.FailedUrl,
            CancelRedirectUrl = request.CancelUrl,
            Pm = await KeepAvailable(request.Methods, cancellationToken),
            Fields = request.Fields.ToDictionary(field => field.Key, field => new { field.Value })
        };

        var data = await Send(HttpMethod.Post, "Gateway/", body, cancellationToken) ?? throw new PaymentProviderException("Payrexx answered 404.");
        var gateway = ReadGateway(data[0]);

        if (string.IsNullOrEmpty(gateway.Link))
            throw new PaymentProviderException("Payrexx created a Gateway without a link.");

        return gateway;
    }

    ///<inheritdoc />
    public async Task<PayrexxGateway?> GetGateway(long gatewayId, bool allowCached, CancellationToken cancellationToken)
    {
        var cacheKey = $"payrexx:gateway:{gatewayId}";

        if (allowCached && cache.TryGetValue(cacheKey, out PayrexxGateway? cached))
            return cached;

        var data = await Send(HttpMethod.Get, $"Gateway/{gatewayId}/", null, cancellationToken);
        var gateway = data is null ? null : ReadGateway(data.Value[0]);

        if (settings.StatusCacheSeconds > 0)
            cache.Set(cacheKey, gateway, TimeSpan.FromSeconds(settings.StatusCacheSeconds));

        return gateway;
    }

    ///<inheritdoc />
    public Task DeleteGateway(long gatewayId, CancellationToken cancellationToken)
        => Send(HttpMethod.Delete, $"Gateway/{gatewayId}/", null, cancellationToken);

    /// <summary>
    /// Payrexx refuses the whole request if it names a method the account does not have (American Express, say)
    /// </summary>
    private async Task<List<string>?> KeepAvailable(IReadOnlyList<string>? wanted, CancellationToken cancellationToken)
    {
        if (wanted is null)
            return null;

        if (!cache.TryGetValue(MethodsCacheKey, out HashSet<string>? enabled) || enabled is null)
        {
            try
            {
                var data = await Send(HttpMethod.Get, "PaymentMethod/", null, cancellationToken)
                    ?? throw new PaymentProviderException("Payrexx answered 404.");

                enabled = data.EnumerateArray().Select(method => method.ReadString("id")).OfType<string>().ToHashSet();
                cache.Set(MethodsCacheKey, enabled, MethodsLifetime);
            }
            catch (PaymentProviderException exception)
            {
                logger.LogWarning("The payment page will offer every method: {Reason}", exception.Message);

                return null;
            }
        }

        var available = wanted.Where(enabled.Contains).ToList();

        return available.Count > 0 ? available : null;
    }

    /// <summary>
    /// The "data" of Payrexx's answer (never empty), or null for 404
    /// </summary>
    private async Task<JsonElement?> Send(HttpMethod method, string path, object? body, CancellationToken cancellationToken)
    {
        if (!IsConfigured)
            throw new NotConfiguredException("Online payment is not available at the moment.");

        using var request = new HttpRequestMessage(method, $"{path}?instance={Uri.EscapeDataString(settings.InstanceName)}");
        request.Headers.Add(ApiKeyHeader, settings.ApiKey!.Trim());

        if (body is not null)
            request.Content = JsonContent.Create(body, options: JsonOptions);

        HttpStatusCode statusCode;
        string text;

        try
        {
            using var response = await httpClient.SendAsync(request, cancellationToken);

            statusCode = response.StatusCode;
            text = await response.Content.ReadAsStringAsync(cancellationToken);
        }
        catch (Exception exception) when (exception is HttpRequestException or IOException
            || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new PaymentProviderException($"Payrexx is unreachable: {exception.Message}", exception);
        }

        if (statusCode == HttpStatusCode.NotFound)
            return null;

        if ((int)statusCode is < 200 or > 299)
            throw new PaymentProviderException($"Payrexx answered {(int)statusCode}: {ProviderErrors.ReadMessage(text) ?? "no message"}");

        try
        {
            using var document = JsonDocument.Parse(text);
            var root = document.RootElement;

            // Some errors come back as HTTP 200 with "status": "error"
            if (root.ReadString("status") != "success" || !root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array
                || data.GetArrayLength() == 0)
                throw new PaymentProviderException($"Payrexx refused: {ProviderErrors.ReadMessage(text) ?? "unexpected answer"}");

            return data.Clone();
        }
        catch (JsonException exception)
        {
            throw new PaymentProviderException("Payrexx did not answer with JSON.", exception);
        }
    }

    private static PayrexxGateway ReadGateway(JsonElement gateway)
    {
        if (ReadNumber(gateway, "id") is not { } id || gateway.ReadString("status") is not { } status)
            throw new PaymentProviderException("Payrexx sent a Gateway without an id or status.");

        var transactions = ReadArray(gateway, "invoices").SelectMany(invoice => ReadArray(invoice, "transactions")).ToList();

        // The one that was paid: earlier tries may have been declined
        var transaction = transactions.FirstOrDefault(t => t.ReadString("status") == "confirmed");

        if (transaction.ValueKind == JsonValueKind.Undefined)
            transaction = transactions.FirstOrDefault(t => t.ReadString("status") is "refunded" or "partially-refunded");

        if (transaction.ValueKind == JsonValueKind.Undefined)
            transaction = transactions.FirstOrDefault();

        var brand = transaction.ValueKind == JsonValueKind.Object && transaction.TryGetProperty("payment", out var payment)
            ? payment.ReadString("brand")
            : null;

        return new PayrexxGateway(id, status, gateway.ReadString("link"), gateway.ReadString("referenceId"), ReadNumber(gateway, "amount"),
            gateway.ReadString("currency"), brand, transaction.ReadString("mode") == "TEST", ReadTime(transaction.ReadString("time")));
    }

    private static long? ReadNumber(JsonElement element, string name)
        => element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
            && value.TryGetInt64(out var number)
                ? number
                : null;

    private static IEnumerable<JsonElement> ReadArray(JsonElement element, string name)
        => element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Array
            ? value.EnumerateArray()
            : [];

    /// <summary>
    /// "2026-12-30T02:04:26+01:00"; a time without an offset is Swiss time
    /// </summary>
    private static DateTimeOffset? ReadTime(string? value)
    {
        if (!DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var time))
            return null;

        return time.Kind == DateTimeKind.Utc ? new DateTimeOffset(time) : new DateTimeOffset(time, SwissTime.GetUtcOffset(time));
    }
}
