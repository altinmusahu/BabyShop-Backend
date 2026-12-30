using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Domain.Utils.Services;

public interface IStockAlertService
{
    /// <summary>
    /// Remembers to send one e-mail when a sold-out Variant is back. Asking twice changes nothing
    /// </summary>
    /// <param name="languages">The customer's languages, preferred first</param>
    Task CreateAlert(Guid productVariantId, CreateStockAlertRequestDto requestDto, IEnumerable<string> languages, CancellationToken cancellationToken);

    /// <summary>
    /// Sends the alerts whose Variant is in stock again, a limited number at a time. Returns whether there may be more
    /// </summary>
    Task<bool> SendDueAlerts(CancellationToken cancellationToken);

    /// <summary>
    /// Lets every alert that failed wait again. Returns how many
    /// </summary>
    Task<int> RetryFailed(CancellationToken cancellationToken);
}
