using BabyShop.Domain.Entities;

namespace BabyShop.Domain.Utils.Repositories;

public interface IStockAlertRepository
{
    /// <summary>
    /// What can be bought of a Variant now, or null if it does not exist or is not sold any more
    /// </summary>
    Task<int?> GetAvailable(Guid productVariantId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the tracked alert of this address for this Variant that was not sent yet, or null
    /// </summary>
    Task<StockAlert?> GetOpenAlertForUpdate(Guid productVariantId, string email, CancellationToken cancellationToken);

    /// <summary>
    /// How many alerts this address still waits for
    /// </summary>
    Task<int> CountOpenAlerts(string email, CancellationToken cancellationToken);

    /// <summary>
    /// Saves a new alert. Does nothing if another request saved the same one at the same moment
    /// </summary>
    Task AddAlert(StockAlert alert, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the tracked alerts that failed for good, for changes
    /// </summary>
    Task<List<StockAlert>> GetFailedAlertsForUpdate(CancellationToken cancellationToken);

    /// <summary>
    /// Reserves the next alert whose Variant is in stock, for the given time, and returns it tracked with its Variant, Product and
    /// translations; null if there is none. Two instances never get the same one. If the reservation runs out it is due again
    /// </summary>
    Task<StockAlert?> ClaimNextDue(TimeSpan reservation, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);
}
