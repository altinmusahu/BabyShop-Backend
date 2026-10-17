using BabyShop.Domain.Entities;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class ShipmentRepository(BabyShopDbContext context) : IShipmentRepository
{
    ///<inheritdoc />
    public Task<Order?> GetOrderWithShipments(Guid orderId, CancellationToken cancellationToken)
        => context.Orders
            .Include(o => o.Items)
            .Include(o => o.Shipments).ThenInclude(s => s.Items)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

    ///<inheritdoc />
    public void AddShipment(Shipment shipment) => context.Shipments.Add(shipment);

    ///<inheritdoc />
    public Task<Shipment?> GetShipment(Guid shipmentId, CancellationToken cancellationToken)
        => context.Shipments.FirstOrDefaultAsync(s => s.Id == shipmentId, cancellationToken);

    ///<inheritdoc />
    public Task<ShipmentResponseDto?> GetShipmentById(Guid shipmentId, CancellationToken cancellationToken)
        => Project(context.Shipments.AsNoTracking().Where(s => s.Id == shipmentId)).FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public Task<List<ShipmentResponseDto>> GetShipmentsForOrder(Guid orderId, CancellationToken cancellationToken)
        => Project(context.Shipments.AsNoTracking().Where(s => s.OrderId == orderId).OrderBy(s => s.CreatedAt)).ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);

    private static IQueryable<ShipmentResponseDto> Project(IQueryable<Shipment> query)
        => query.Select(s => new ShipmentResponseDto(s.Id, s.OrderId, s.Carrier, s.TrackingNumber, s.TrackingUrl, s.Status, s.ShippedAt,
            s.DeliveredAt, s.Items.Select(i => new ShipmentItemResponseDto(i.Id, i.OrderItemId, i.Quantity)).ToList()));
}
