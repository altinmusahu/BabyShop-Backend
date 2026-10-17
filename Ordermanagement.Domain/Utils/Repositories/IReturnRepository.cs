using BabyShop.Domain.Entities;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IReturnRepository
{
    /// <summary>
    /// Returns an Order with its items (read only), or null
    /// </summary>
    Task<Order?> GetOrderWithItems(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a Return Request (with its items) in database
    /// </summary>
    Task CreateReturn(ReturnRequest returnRequest, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a tracked Return Request with its items and their order items for changes, or null
    /// </summary>
    Task<ReturnRequest?> GetReturnWithItems(Guid returnRequestId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a Return Request by id, or null
    /// </summary>
    Task<ReturnRequestResponseDto?> GetReturnById(Guid returnRequestId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the Return Requests of an Order
    /// </summary>
    Task<List<ReturnRequestResponseDto>> GetReturnsForOrder(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);
}
