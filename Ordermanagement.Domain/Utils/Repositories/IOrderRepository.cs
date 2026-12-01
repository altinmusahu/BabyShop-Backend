using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IOrderRepository
{
    /// <summary>
    /// Returns a tracked Cart with everything checkout needs (variants, products, translations, images, stock, gift list items), or null
    /// </summary>
    Task<Cart?> GetCartForCheckout(Guid cartId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a Shipping Method with its translations, or null
    /// </summary>
    Task<ShippingMethod?> GetShippingMethod(Guid shippingMethodId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds an Order (generates its id). Does not save
    /// </summary>
    void AddOrder(Order order);

    /// <summary>
    /// Removes a Cart and its items. Does not save
    /// </summary>
    void RemoveCart(Cart cart);

    /// <summary>
    /// Returns a tracked Order with its items for changes, or null
    /// </summary>
    Task<Order?> GetOrderWithItems(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns an Order with its items, or null
    /// </summary>
    Task<OrderResponseDto?> GetOrderById(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns one page of Orders, filtered by User and/or Status, newest first
    /// </summary>
    Task<PagedResponse<OrderListItemResponseDto>> GetOrders(Guid? userId, OrderStatus? status, DateTime? startTime, DateTime? endTime, int page, int pageSize, Guid? supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the status history of an Order, oldest first
    /// </summary>
    Task<List<OrderStatusHistoryResponseDto>> GetStatusHistory(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Get Grand total by day
    /// </summary>
    /// <param name="day">day</param>
    /// <param name="cancellationToken">cancellation token</param>
    /// <returns><seealso cref="decimal"/></returns>
    Task<decimal> GetGrandTotalByDay(DateTime day, Guid? supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Get number of orders
    /// </summary>
    /// <param name="cancellationToken">cancellation token</param>
    /// <returns><seealso cref="int"/></returns>
    Task<int> GetNumberOfOrders(Guid? supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);

    /// <summary>
    /// Whether an Order holds at least one product of a supplier
    /// </summary>
    Task<bool> HasSupplierItems(Guid orderId, Guid supplierId, CancellationToken cancellationToken);
}
