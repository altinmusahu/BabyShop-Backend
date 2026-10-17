using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class ShipmentService(IShipmentRepository repository) : IShipmentService
{
    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreateShipment(CreateShipmentRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.Items.Count == 0)
            throw new BusinessRuleException("A shipment needs at least one item.");

        var order = await repository.GetOrderWithShipments(requestDto.OrderId, cancellationToken)
            ?? throw new NotFoundException(nameof(Order), requestDto.OrderId);

        if (order.Status is OrderStatus.Pending or OrderStatus.Cancelled)
            throw new BusinessRuleException($"A {order.Status} order cannot be shipped.");

        var shipment = Shipment.Create(order.Id, requestDto.Carrier, requestDto.TrackingNumber, requestDto.TrackingUrl);

        foreach (var item in requestDto.Items)
        {
            var orderItem = order.Items.FirstOrDefault(i => i.Id == item.OrderItemId)
                ?? throw new BusinessRuleException($"Order item '{item.OrderItemId}' is not part of this order.");

            var left = orderItem.Quantity - ShippedQuantity(order, orderItem.Id, includePending: true);

            if (item.Quantity <= 0 || item.Quantity > left)
                throw new BusinessRuleException($"Quantity for '{orderItem.ProductName}' must be between 1 and {left}.");

            shipment.AddItem(item.OrderItemId, item.Quantity);
        }

        repository.AddShipment(shipment);

        await repository.SaveChanges(cancellationToken);

        return new CreatedResponseDto(shipment.Id);
    }

    ///<inheritdoc />
    public async Task<ShipmentResponseDto> GetShipmentById(Guid shipmentId, CancellationToken cancellationToken)
        => await repository.GetShipmentById(shipmentId, cancellationToken) ?? throw new NotFoundException(nameof(Shipment), shipmentId);

    ///<inheritdoc />
    public Task<List<ShipmentResponseDto>> GetShipmentsForOrder(Guid orderId, CancellationToken cancellationToken)
        => repository.GetShipmentsForOrder(orderId, cancellationToken);

    ///<inheritdoc />
    public async Task UpdateStatus(Guid shipmentId, UpdateShipmentStatusRequestDto requestDto, CancellationToken cancellationToken)
    {
        var shipment = await repository.GetShipment(shipmentId, cancellationToken) ?? throw new NotFoundException(nameof(Shipment), shipmentId);

        shipment.UpdateStatus(requestDto.Status);

        // Loads the order with all its shipments (including this tracked one) to work out the fulfillment status
        var order = await repository.GetOrderWithShipments(shipment.OrderId, cancellationToken)
            ?? throw new NotFoundException(nameof(Order), shipment.OrderId);

        var fullyShipped = order.Items.All(i => ShippedQuantity(order, i.Id, includePending: false) >= i.Quantity);
        var anyShipped = order.Items.Any(i => ShippedQuantity(order, i.Id, includePending: false) > 0);
        var allDelivered = fullyShipped && order.Shipments
            .Where(s => s.Status != ShipmentStatus.Pending)
            .All(s => s.Status == ShipmentStatus.Delivered);

        order.SetFulfillmentStatus(allDelivered ? FulfillmentStatus.Delivered
            : fullyShipped ? FulfillmentStatus.Shipped
            : anyShipped ? FulfillmentStatus.PartiallyShipped
            : FulfillmentStatus.Unfulfilled);

        await repository.SaveChanges(cancellationToken);
    }

    private static int ShippedQuantity(Order order, Guid orderItemId, bool includePending)
        => order.Shipments
            .Where(s => s.Status != ShipmentStatus.Returned && (includePending || s.Status != ShipmentStatus.Pending))
            .SelectMany(s => s.Items)
            .Where(i => i.OrderItemId == orderItemId)
            .Sum(i => i.Quantity);
}
