using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class StockRepository(BabyShopDbContext context) : IStockRepository
{
    ///<inheritdoc />
    public async Task AdjustStock(Guid productVariantId, int quantityChange, StockMovementType type, Guid? orderId, Guid? purchaseOrderId,
        Guid? returnRequestId, string? note, Guid? createdByUserId, CancellationToken cancellationToken)
    {
        // Look in the change tracker first so two changes of the same variant in one save use the same row
        var stockItem = context.StockItems.Local.FirstOrDefault(s => s.ProductVariantId == productVariantId)
            ?? await context.StockItems.FirstOrDefaultAsync(s => s.ProductVariantId == productVariantId, cancellationToken);

        if (stockItem is null)
        {
            stockItem = StockItems.Create(productVariantId, 0, 0, 0);
            await context.StockItems.AddAsync(stockItem, cancellationToken);
        }

        stockItem.AdjustOnHand(quantityChange);

        await context.StockMovements.AddAsync(StockMovement.Create(productVariantId, type, quantityChange, orderId, purchaseOrderId, returnRequestId,
            note, createdByUserId), cancellationToken);
    }

    ///<inheritdoc />
    public Task<bool> VariantExists(Guid productVariantId, CancellationToken cancellationToken)
        => context.ProductVariants.AnyAsync(v => v.Id == productVariantId, cancellationToken);

    ///<inheritdoc />
    public Task<StockResponseDto?> GetStock(Guid productVariantId, CancellationToken cancellationToken)
        => context.StockItems
            .AsNoTracking()
            .Where(s => s.ProductVariantId == productVariantId)
            .Select(s => new StockResponseDto(s.ProductVariantId, s.QuantityOnHand, s.QuantityReserved, s.QuantityOnHand - s.QuantityReserved,
                s.ReorderLevel))
            .FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public Task<List<StockMovementResponseDto>> GetMovements(Guid productVariantId, CancellationToken cancellationToken)
        => context.StockMovements
            .AsNoTracking()
            .Where(m => m.ProductVariantId == productVariantId)
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => new StockMovementResponseDto(m.Id, m.ProductVariantId, m.Type, m.QuantityChange, m.OrderId, m.PurchaseOrderId,
                m.ReturnRequestId, m.Note, m.CreatedAt))
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
