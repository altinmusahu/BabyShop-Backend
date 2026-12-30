namespace BabyShop.Domain.Utils.Services;

public interface IEmailSender
{
    /// <summary>
    /// Whether e-mails can be sent at all
    /// </summary>
    bool IsConfigured { get; }

    /// <summary>
    /// Sends an e-mail. Never throws for a refused or failed one, the result says what happened
    /// </summary>
    /// <param name="idempotencyKey">An e-mail with the same key is sent only once, however often it is tried</param>
    Task<EmailSendResult> Send(EmailMessage message, string idempotencyKey, CancellationToken cancellationToken);
}

public record EmailMessage(string To, string ReplyTo, string Subject, string Html, IReadOnlyList<EmailAttachment> Attachments);

/// <summary>
/// A file of an e-mail
/// </summary>
/// <param name="ContentId">Set for pictures shown inside the text ("cid:…")</param>
public record EmailAttachment(string FileName, string ContentType, byte[] Content, string? ContentId = null);

/// <summary>
/// What happened to an e-mail
/// </summary>
/// <param name="Error">Null if it was sent</param>
/// <param name="CanRetry">Whether the same request may work later</param>
public record EmailSendResult(string? Error, bool CanRetry)
{
    public static readonly EmailSendResult Sent = new(null, false);

    public bool IsSent => Error is null;
}
