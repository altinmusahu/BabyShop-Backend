using System.Collections.Concurrent;
using System.Net;
using System.Text.Json.Nodes;

namespace BabyShop.Tests.Support;

/// <summary>
/// Behaves like Resend's API: a message with the same key arrives once
/// </summary>
public class FakeResend : HttpMessageHandler
{
    public const string ApiKey = "re_secret_key";

    private readonly object keysLock = new();
    private readonly Dictionary<string, string> payloads = [];

    public ConcurrentQueue<Mail> Inbox { get; } = new();

    public int Requests;

    /// <summary>
    /// Answers instead of the fake when it returns something
    /// </summary>
    public Func<HttpRequestMessage, HttpResponseMessage?>? Override { get; set; }

    public record Mail(string Key, JsonObject Body)
    {
        public string To => (string)Body["to"]![0]!;
        public string Subject => (string)Body["subject"]!;
        public string Html => (string)Body["html"]!;
        public JsonArray Attachments => Body["attachments"]!.AsArray();
    }

    public List<Mail> To(string address) => Inbox.Where(mail => mail.To == address).OrderBy(mail => mail.Key).ToList();

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref Requests);

        if (Override?.Invoke(request) is { } answer)
            return answer;

        if (request.RequestUri!.ToString() != "https://api.resend.com/emails" || request.Headers.Authorization?.ToString() != $"Bearer {ApiKey}")
            return FakePayrexx.Json(HttpStatusCode.Unauthorized, new { name = "validation_error", message = "API key is invalid" });

        var text = await request.Content!.ReadAsStringAsync(cancellationToken);
        var key = request.Headers.GetValues("Idempotency-Key").Single();

        lock (keysLock)
        {
            if (payloads.TryGetValue(key, out var earlier))
                return earlier == text
                    ? FakePayrexx.Json(HttpStatusCode.OK, new { id = "same" })
                    : FakePayrexx.Json(HttpStatusCode.Conflict, new { name = "invalid_idempotent_request", message = "Different payload" });

            payloads[key] = text;
        }

        Inbox.Enqueue(new Mail(key, JsonNode.Parse(text)!.AsObject()));

        return FakePayrexx.Json(HttpStatusCode.OK, new { id = Guid.NewGuid() });
    }
}
