using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace BabyShop.Tests.Support;

/// <summary>
/// Behaves like Payrexx's API, for an account without American Express and Apple Pay
/// </summary>
public class FakePayrexx : HttpMessageHandler
{
    public const string Instance = "fronagency";
    public const string ApiKey = "payrexx-secret-key";

    private static readonly string[] AccountMethods = ["visa", "mastercard", "twint", "post-finance-pay"];

    private int lastId = 40_000_000;

    public ConcurrentDictionary<long, JsonObject> Gateways { get; } = new();

    public ConcurrentQueue<string> Requests { get; } = new();

    /// <summary>
    /// Answers instead of the fake when it returns something
    /// </summary>
    public Func<HttpRequestMessage, HttpResponseMessage?>? Override { get; set; }

    public JsonObject LatestFor(Guid orderId)
        => Gateways.Values.Where(g => (string?)g["referenceId"] == orderId.ToString()).MaxBy(g => (long)g["id"]!)!;

    public int CountFor(Guid orderId) => Gateways.Values.Count(g => (string?)g["referenceId"] == orderId.ToString());

    public static void Pay(JsonObject gateway, string brand = "twint", string mode = "LIVE", string status = "confirmed",
        string time = "2026-12-30T00:30:00+01:00")
    {
        gateway["invoices"] = new JsonArray(new JsonObject
        {
            ["transactions"] = new JsonArray(
                new JsonObject { ["status"] = "declined", ["mode"] = mode, ["time"] = "2026-01-01T00:00:00+01:00", ["payment"] = new JsonObject { ["brand"] = "visa" } },
                new JsonObject { ["status"] = status, ["mode"] = mode, ["time"] = time, ["payment"] = new JsonObject { ["brand"] = brand } })
        });
        gateway["status"] = status;
    }

    public static HttpResponseMessage Json(HttpStatusCode status, object body)
        => new(status) { Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json") };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var uri = request.RequestUri!;
        Requests.Enqueue($"{request.Method} {uri.AbsolutePath}");

        if (Override?.Invoke(request) is { } answer)
            return answer;

        if (uri.Host != "api.payrexx.com" || uri.Query != $"?instance={Instance}" || request.Headers.GetValues("X-API-KEY").Single() != ApiKey)
            return Json(HttpStatusCode.Unauthorized, new { status = "error", message = "Wrong key" });

        // Lets requests that arrive together really overlap
        await Task.Delay(20, cancellationToken);

        if (uri.AbsolutePath == "/v1.19/PaymentMethod/")
            return Success(new JsonArray(AccountMethods.Select(id => (JsonNode)new JsonObject { ["id"] = id }).ToArray()));

        if (uri.AbsolutePath == "/v1.19/Gateway/" && request.Method == HttpMethod.Post)
        {
            var gateway = JsonNode.Parse(await request.Content!.ReadAsStringAsync(cancellationToken))!.AsObject();

            if (gateway["pm"] is JsonArray methods && methods.Any(m => !AccountMethods.Contains((string)m!)))
                return Json(HttpStatusCode.BadRequest, new { status = "error", message = "Unknown payment method" });

            var id = Interlocked.Increment(ref lastId);
            gateway["id"] = (long)id;
            gateway["status"] = "waiting";
            gateway["link"] = $"https://{Instance}.payrexx.com/{gateway["language"]}/?payment=h{id}";
            gateway["invoices"] = new JsonArray();
            Gateways[id] = gateway;

            return Success(new JsonArray(gateway.DeepClone()));
        }

        var gatewayId = long.Parse(uri.Segments[3].TrimEnd('/'));

        if (!Gateways.TryGetValue(gatewayId, out var found))
            return Json(HttpStatusCode.NotFound, new { status = "error", message = $"An error occurred: No Gateway found with id {gatewayId}" });

        if (request.Method == HttpMethod.Delete)
            Gateways.TryRemove(gatewayId, out _);

        return Success(new JsonArray(found.DeepClone()));
    }

    private static HttpResponseMessage Success(JsonArray data) => Json(HttpStatusCode.OK, new { status = "success", data });
}
