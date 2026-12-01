using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IReturnService
{
    /// <summary>
    /// Creates a Return Request for items of an Order
    /// </summary>
    Task<CreatedResponseDto> CreateReturn(CreateReturnRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a Return Request by id
    /// </summary>
    Task<ReturnRequestResponseDto> GetReturnById(Guid returnRequestId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the Return Requests of an Order
    /// </summary>
    Task<List<ReturnRequestResponseDto>> GetReturnsForOrder(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one page of all Return Requests for the admin returns list, newest first
    /// </summary>
    /// <param name="status">Status filter, optional</param>
    /// <param name="search">Return number or order number (whole numbers), or part of the order email, optional</param>
    /// <param name="page">Page, starting at 1</param>
    /// <param name="pageSize">Page size, 1 to 100</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns><seealso cref="PagedResponse{T}"/> of <seealso cref="ReturnListItemResponseDto"/></returns>
    Task<PagedResponse<ReturnListItemResponseDto>> GetReturns(ReturnStatus? status, string? search, int page, int pageSize,
        Guid? supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Changes the status of a Return Request. Receiving it puts the restock items back into stock
    /// </summary>
    Task UpdateStatus(Guid returnRequestId, UpdateReturnStatusRequestDto requestDto, CancellationToken cancellationToken);
}
