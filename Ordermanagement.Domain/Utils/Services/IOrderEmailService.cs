using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

/// <summary>
/// The e-mails of a paid Order: the invoice with its PDF, and the thank-you
/// </summary>
public interface IOrderEmailService
{
    /// <summary>
    /// Sends every e-mail that is due. Without an e-mail provider they stay in the database
    /// </summary>
    Task SendDueEmails(CancellationToken cancellationToken);

    /// <summary>
    /// Gets the e-mails of an Order and whether they were sent
    /// </summary>
    Task<List<OrderEmailResponseDto>> GetEmails(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Queues both e-mails of a paid Order again
    /// </summary>
    Task<List<OrderEmailResponseDto>> SendAgain(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Queues every failed e-mail again, after the setup was fixed. Returns how many
    /// </summary>
    Task<int> RetryFailed(CancellationToken cancellationToken);
}
