using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils.Services;
using Microsoft.Extensions.Options;

namespace BabyShop.Infrastructure.Clients;

/// <summary>
/// Sends e-mails with Resend (https://resend.com/docs)
/// </summary>
public class ResendEmailSender(HttpClient httpClient, IOptions<ResendSettings> resendOptions, IOptions<EmailSettings> emailOptions) : IEmailSender
{
    public const string BaseUrl = "https://api.resend.com/";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    ///<inheritdoc />
    public bool IsConfigured => resendOptions.Value.IsConfigured;

    ///<inheritdoc />
    public async Task<EmailSendResult> Send(EmailMessage message, string idempotencyKey, CancellationToken cancellationToken)
    {
        var from = emailOptions.Value.From;

        using var request = new HttpRequestMessage(HttpMethod.Post, "emails");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", resendOptions.Value.ApiKey!.Trim());
        request.Headers.Add("Idempotency-Key", idempotencyKey);
        request.Content = JsonContent.Create(new
        {
            From = string.IsNullOrWhiteSpace(from) ? new EmailSettings().From : from.Trim(),
            To = new[] { message.To },
            message.ReplyTo,
            message.Subject,
            message.Html,
            Attachments = message.Attachments.Select(file => new
            {
                Filename = file.FileName,
                Content = Convert.ToBase64String(file.Content),
                file.ContentType,
                file.ContentId
            })
        }, options: JsonOptions);

        try
        {
            using var response = await httpClient.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
                return EmailSendResult.Sent;

            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            // This key was used within 24 hours: an earlier try whose answer got lost did arrive
            if (response.StatusCode == HttpStatusCode.Conflict && body.Contains("invalid_idempotent_request", StringComparison.Ordinal))
                return EmailSendResult.Sent;

            var error = $"Resend answered {(int)response.StatusCode}: {ProviderErrors.ReadMessage(body) ?? "no message"}";

            // 409 here: another try with the same key is still running
            var canRetry = (int)response.StatusCode >= 500
                || response.StatusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.RequestTimeout or HttpStatusCode.Conflict;

            return new EmailSendResult(error, canRetry);
        }
        catch (Exception exception) when (exception is HttpRequestException or IOException
            || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            return new EmailSendResult($"Resend is unreachable: {exception.Message}", true);
        }
    }
}
