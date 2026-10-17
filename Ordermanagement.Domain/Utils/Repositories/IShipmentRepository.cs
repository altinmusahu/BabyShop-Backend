using BabyShop.Domain.Entities;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IShipmentRepository
{
    /// <summary>
    /// Returns a tracked Order with its items and shipments (with their items), or null
    /// </summary>
    Task<Order?> GetOrderWithShipments(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a Shipment (generates its id). Does not save
    /// </summary>
    void AddShipment(Shipment shipment);

    /// <summary>
    /// Returns a tracked Shipment for changes, or null
    /// </summary>
    Task<Shipment?> GetShipment(Guid shipmentId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a Shipment by id, or null
    /// </summary>
    Task<ShipmentResponseDto?> GetShipmentById(Guid shipmentId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the Shipments of an Order
    /// </summary>
    Task<List<ShipmentResponseDto>> GetShipmentsForOrder(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);
}
