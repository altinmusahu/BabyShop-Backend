using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class OrderEmailRepository(BabyShopDbContext context) : IOrderEmailRepository
{
    ///<inheritdoc />
    public Task<List<OrderEmail>> GetEmailsForUpdate(Guid orderId, CancellationToken cancellationToken)
        => context.OrderEmails.Where(e => e.OrderId == orderId).ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task<List<OrderEmail>> GetFailedEmailsForUpdate(CancellationToken cancellationToken)
        => context.OrderEmails.Where(e => e.Status == OrderEmailStatus.Failed).ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task<List<OrderEmailResponseDto>> GetEmails(Guid orderId, CancellationToken cancellationToken)
        => context.OrderEmails
            .AsNoTracking()
            .Where(e => e.OrderId == orderId)
            .OrderBy(e => e.Kind)
            .Select(e => new OrderEmailResponseDto(e.Id, e.OrderId, e.Kind, e.Status, e.Attempts, e.SentAt, e.LastError, e.CreatedAt))
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public void AddEmail(OrderEmail email) => context.OrderEmails.Add(email);

    ///<inheritdoc />
    public async Task<OrderEmail?> ClaimNextDue(TimeSpan reservation, CancellationToken cancellationToken)
    {
        context.ChangeTracker.Clear();

        while (true)
        {
            var now = DateTimeOffset.UtcNow;

            var candidate = await context.OrderEmails
                .AsNoTracking()
                .Where(e => e.Status == OrderEmailStatus.Pending && e.NextAttemptAt <= now)
                .OrderBy(e => e.NextAttemptAt)
                .Select(e => new { e.Id, e.Attempts })
                .FirstOrDefaultAsync(cancellationToken);

            if (candidate is null)
                return null;

            // The database decides who gets it: for a second instance the attempts no longer match
            var claimed = await context.OrderEmails
                .Where(e => e.Id == candidate.Id && e.Attempts == candidate.Attempts && e.Status == OrderEmailStatus.Pending
                    && e.NextAttemptAt <= now)
                .ExecuteUpdateAsync(set => set
                    .SetProperty(e => e.Attempts, e => e.Attempts + 1)
                    .SetProperty(e => e.NextAttemptAt, now + reservation), cancellationToken);

            if (claimed == 0)
                continue;

            return await context.OrderEmails
                .Include(e => e.Payment)
                .Include(e => e.Order).ThenInclude(o => o.Items.OrderBy(i => i.Id))
                .FirstAsync(e => e.Id == candidate.Id, cancellationToken);
        }
    }

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
