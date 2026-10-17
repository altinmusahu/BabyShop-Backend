using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IShipmentService
{
    /// <summary>
    /// Creates a Shipment (parcel) for items of an Order
    /// </summary>
    Task<CreatedResponseDto> CreateShipment(CreateShipmentRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a Shipment by id
    /// </summary>
    Task<ShipmentResponseDto> GetShipmentById(Guid shipmentId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the Shipments of an Order
    /// </summary>
    Task<List<ShipmentResponseDto>> GetShipmentsForOrder(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Changes the status of a Shipment and the fulfillment status of its Order
    /// </summary>
    Task UpdateStatus(Guid shipmentId, UpdateShipmentStatusRequestDto requestDto, CancellationToken cancellationToken);
}
