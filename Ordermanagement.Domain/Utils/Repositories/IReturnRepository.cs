using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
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
    /// Returns one page of all Return Requests, newest first, filtered and searched in the database
    /// </summary>
    /// <param name="status">Status filter, optional</param>
    /// <param name="search">Return number or order number (whole numbers), or part of the order email, optional</param>
    /// <param name="page">Page, starting at 1</param>
    /// <param name="pageSize">Page size</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    Task<PagedResponse<ReturnListItemResponseDto>> GetReturns(ReturnStatus? status, string? search, int page, int pageSize,
        Guid? supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);
}
