using BabyShop.Domain.Entities;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IShippingMethodRepository
{
    /// <summary>
    /// Creates a Shipping Method (with its translations) in database
    /// </summary>
    Task CreateShippingMethod(ShippingMethod shippingMethod, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a shipping method code is already used
    /// </summary>
    Task<bool> CodeExists(string code, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the active Shipping Methods with names in a language, ordered by sort order
    /// </summary>
    Task<List<ShippingMethodResponseDto>> GetShippingMethods(string language, CancellationToken cancellationToken);
}
