using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class PurchaseOrderRepository(BabyShopDbContext context) : IPurchaseOrderRepository
{
    ///<inheritdoc />
    public async Task CreatePurchaseOrder(PurchaseOrder purchaseOrder, CancellationToken cancellationToken)
    {
        await context.PurchaseOrders.AddAsync(purchaseOrder, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<bool> SupplierExists(Guid supplierId, CancellationToken cancellationToken)
        => context.Suppliers.AnyAsync(s => s.Id == supplierId && !s.IsDeleted, cancellationToken);

    ///<inheritdoc />
    public Task<List<Guid>> GetExistingVariantIds(List<Guid> productVariantIds, CancellationToken cancellationToken)
        => context.ProductVariants
            .Where(v => productVariantIds.Contains(v.Id))
            .Select(v => v.Id)
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task<PurchaseOrder?> GetPurchaseOrderWithLines(Guid purchaseOrderId, CancellationToken cancellationToken)
        => context.PurchaseOrders
            .Include(po => po.Lines)
            .FirstOrDefaultAsync(po => po.Id == purchaseOrderId, cancellationToken);

    ///<inheritdoc />
    public Task<PurchaseOrderResponseDto?> GetPurchaseOrderById(Guid purchaseOrderId, CancellationToken cancellationToken)
        => Project(context.PurchaseOrders.AsNoTracking().Where(po => po.Id == purchaseOrderId))
            .FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public Task<List<PurchaseOrderResponseDto>> GetPurchaseOrders(Guid? supplierId, PurchaseOrderStatus? status, CancellationToken cancellationToken)
    {
        var query = context.PurchaseOrders.AsNoTracking();

        if (supplierId is not null)
            query = query.Where(po => po.SupplierId == supplierId);

        if (status is not null)
            query = query.Where(po => po.Status == status);

        return Project(query.OrderByDescending(po => po.CreatedAt)).ToListAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);

    private static IQueryable<PurchaseOrderResponseDto> Project(IQueryable<PurchaseOrder> query)
        => query.Select(po => new PurchaseOrderResponseDto(po.Id, po.Number, po.SupplierId, po.Supplier.Name, po.Status, po.Currency, po.TotalCost,
            po.OrderedAt, po.ExpectedDate, po.ReceivedAt, po.Notes,
            po.Lines
                .Select(l => new PurchaseOrderLineResponseDto(l.Id, l.ProductVariantId, l.QuantityOrdered, l.QuantityReceived, l.UnitCost))
                .ToList()));
}
