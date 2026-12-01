using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IOrderService
{
    /// <summary>
    /// Turns a Cart into a placed Order: copies prices and names, takes the stock and empties the cart
    /// </summary>
    Task<OrderResponseDto> PlaceOrder(PlaceOrderRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets an Order by id
    /// </summary>
    Task<OrderResponseDto> GetOrderById(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one page of Orders, filtered by User and/or Status
    /// </summary>
    Task<PagedResponse<OrderListItemResponseDto>> GetOrders(Guid? userId, OrderStatus? status, DateTime? startTime, DateTime? endTime, int page, int pageSize, Guid? supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Changes the status of an Order. Cancelling puts the items back into stock
    /// </summary>
    Task ChangeStatus(Guid orderId, ChangeOrderStatusRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the status history of an Order
    /// </summary>
    Task<List<OrderStatusHistoryResponseDto>> GetStatusHistory(Guid orderId, CancellationToken cancellationToken);
    
    /// <summary>
    /// Gets grand total by day
    /// </summary>
    /// <param name="day">day</param>
    /// <param name="cancellationToken">cancellation token</param>
    /// <returns></returns>
    Task<decimal?> GetGrandTotalByDay(DateTime day, Guid? supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Get number of orders
    /// </summary>
    /// <param name="cancellationToken">cancellation token</param>
    /// <returns><seealso cref="int"/></returns>
    Task<int> GetNumberOfOrders(Guid? supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Whether an Order holds at least one product of a supplier
    /// </summary>
    Task<bool> HasSupplierItems(Guid orderId, Guid supplierId, CancellationToken cancellationToken);
}
