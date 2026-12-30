using BabyShop.Domain.Entities;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IOrderEmailRepository
{
    /// <summary>
    /// Returns the tracked e-mails of an Order for changes
    /// </summary>
    Task<List<OrderEmail>> GetEmailsForUpdate(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the tracked e-mails that failed for good, for changes
    /// </summary>
    Task<List<OrderEmail>> GetFailedEmailsForUpdate(CancellationToken cancellationToken);

    /// <summary>
    /// Returns the e-mails of an Order
    /// </summary>
    Task<List<OrderEmailResponseDto>> GetEmails(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds an e-mail. Does not save
    /// </summary>
    void AddEmail(OrderEmail email);

    /// <summary>
    /// Reserves the next e-mail that is due, for the given time, and returns it tracked with its Order, items and Payment; null if
    /// none is due. Two instances never get the same one. If the reservation runs out it is due again
    /// </summary>
    Task<OrderEmail?> ClaimNextDue(TimeSpan reservation, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);
}
