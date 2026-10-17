using BabyShop.Domain.Enums;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IPurchaseOrderService
{
    /// <summary>
    /// Creates a draft Purchase Order with its lines
    /// </summary>
    Task<CreatedResponseDto> CreatePurchaseOrder(CreatePurchaseOrderRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets Purchase Orders, filtered by Supplier and/or Status
    /// </summary>
    Task<List<PurchaseOrderResponseDto>> GetPurchaseOrders(Guid? supplierId, PurchaseOrderStatus? status, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a Purchase Order by id
    /// </summary>
    Task<PurchaseOrderResponseDto> GetPurchaseOrderById(Guid purchaseOrderId, CancellationToken cancellationToken);

    /// <summary>
    /// Marks a draft Purchase Order as sent to the Supplier
    /// </summary>
    Task MarkOrdered(Guid purchaseOrderId, CancellationToken cancellationToken);

    /// <summary>
    /// Receives all lines and adds them to the stock
    /// </summary>
    Task Receive(Guid purchaseOrderId, Guid? receivedByUserId, CancellationToken cancellationToken);
}
