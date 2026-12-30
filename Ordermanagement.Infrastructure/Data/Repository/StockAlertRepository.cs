using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BabyShop.Infrastructure.Data.Repository;

public class StockAlertRepository(BabyShopDbContext context) : IStockAlertRepository
{
    ///<inheritdoc />
    public Task<int?> GetAvailable(Guid productVariantId, CancellationToken cancellationToken)
        => context.ProductVariants
            .Where(v => v.Id == productVariantId && v.IsActive)
            .Select(v => (int?)v.StockItems.Sum(s => s.QuantityOnHand - s.QuantityReserved))
            .FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public Task<StockAlert?> GetOpenAlertForUpdate(Guid productVariantId, string email, CancellationToken cancellationToken)
        => context.StockAlerts.FirstOrDefaultAsync(a => a.ProductVariantId == productVariantId && a.Email == email
            && a.Status != StockAlertStatus.Sent, cancellationToken);

    ///<inheritdoc />
    public Task<int> CountOpenAlerts(string email, CancellationToken cancellationToken)
        => context.StockAlerts.CountAsync(a => a.Email == email && a.Status != StockAlertStatus.Sent, cancellationToken);

    ///<inheritdoc />
    public async Task AddAlert(StockAlert alert, CancellationToken cancellationToken)
    {
        context.StockAlerts.Add(alert);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // A double click: the alert is already there
            context.Entry(alert).State = EntityState.Detached;
        }
    }

    ///<inheritdoc />
    public Task<List<StockAlert>> GetFailedAlertsForUpdate(CancellationToken cancellationToken)
        => context.StockAlerts.Where(a => a.Status == StockAlertStatus.Failed).ToListAsync(cancellationToken);

    ///<inheritdoc />
    public async Task<StockAlert?> ClaimNextDue(TimeSpan reservation, CancellationToken cancellationToken)
    {
        context.ChangeTracker.Clear();

        while (true)
        {
            var now = DateTimeOffset.UtcNow;

            var candidate = await context.StockAlerts
                .AsNoTracking()
                .Where(a => a.Status == StockAlertStatus.Waiting && a.NextAttemptAt <= now && a.ProductVariant.IsActive
                    && a.ProductVariant.StockItems.Sum(s => s.QuantityOnHand - s.QuantityReserved) > 0)
                .OrderBy(a => a.CreatedAt)
                .Select(a => new { a.Id, a.Attempts })
                .FirstOrDefaultAsync(cancellationToken);

            if (candidate is null)
                return null;

            // The database decides who gets it: for a second instance the attempts no longer match
            var claimed = await context.StockAlerts
                .Where(a => a.Id == candidate.Id && a.Attempts == candidate.Attempts && a.Status == StockAlertStatus.Waiting
                    && a.NextAttemptAt <= now)
                .ExecuteUpdateAsync(set => set
                    .SetProperty(a => a.Attempts, a => a.Attempts + 1)
                    .SetProperty(a => a.NextAttemptAt, now + reservation), cancellationToken);

            if (claimed == 0)
                continue;

            return await context.StockAlerts
                .Include(a => a.ProductVariant).ThenInclude(v => v.Product).ThenInclude(p => p.ProductTranslations)
                .FirstAsync(a => a.Id == candidate.Id, cancellationToken);
        }
    }

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
