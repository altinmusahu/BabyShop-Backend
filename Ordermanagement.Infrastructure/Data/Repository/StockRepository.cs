using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
using BabyShop.Domain.Utils;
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
    public async Task<PagedResponse<StockListItemResponseDto>> GetStockList(string language, string view, string? search, string? sort, int page,
        int pageSize, Guid? supplierId, CancellationToken cancellationToken)
    {
        // Starts from the variants so a variant without a stock row is still listed (the sums are 0, the reorder level falls back to 0)
        var query = context.ProductVariants
            .AsNoTracking()
            .Where(v => supplierId == null || v.Product.SupplierId == supplierId)
            .Select(v => new StockListRow
            {
                VariantId = v.Id,
                ProductId = v.ProductId,
                ProductName = v.Product.ProductTranslations.Where(t => t.Language == language).Select(t => t.Name).FirstOrDefault(),
                Barcode = v.Barcode,
                Size = v.Size,
                Color = v.Color,
                QuantityOnHand = v.StockItems.Sum(s => s.QuantityOnHand),
                QuantityReserved = v.StockItems.Sum(s => s.QuantityReserved),
                ReorderLevel = v.StockItems.Max(s => (int?)s.ReorderLevel) ?? 0
            });

        query = view switch
        {
            StockListViews.Low => query.Where(r => r.QuantityOnHand - r.QuantityReserved <= r.ReorderLevel),
            StockListViews.SoldOut => query.Where(r => r.QuantityOnHand - r.QuantityReserved <= 0),
            _ => query
        };

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = LikePattern.Contains(search.Trim());

            // A missing name is NULL in SQL and never matches, so no null check is needed
            query = query.Where(r => EF.Functions.ILike(r.Barcode, pattern, LikePattern.EscapeCharacter)
                || EF.Functions.ILike(r.ProductName!, pattern, LikePattern.EscapeCharacter));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await Sort(query, sort)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new StockListItemResponseDto(r.VariantId, r.ProductId, r.ProductName, r.Barcode, r.Size, r.Color, r.QuantityOnHand,
                r.QuantityReserved, r.QuantityOnHand - r.QuantityReserved, r.ReorderLevel))
            .ToListAsync(cancellationToken);

        return new PagedResponse<StockListItemResponseDto>(items, page, pageSize, totalCount);
    }

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);

    /// <summary>
    /// Sorts the stock list; the variant id is always the last key so paging is stable
    /// </summary>
    private static IQueryable<StockListRow> Sort(IQueryable<StockListRow> query, string? sort)
        => (sort switch
        {
            "product-asc" => query.OrderBy(r => r.ProductName),
            "product-desc" => query.OrderByDescending(r => r.ProductName),
            "available-desc" => query.OrderByDescending(r => r.QuantityOnHand - r.QuantityReserved).ThenBy(r => r.ProductName),
            "reorder-asc" => query.OrderBy(r => r.ReorderLevel),
            "reorder-desc" => query.OrderByDescending(r => r.ReorderLevel),
            _ => query.OrderBy(r => r.QuantityOnHand - r.QuantityReserved).ThenBy(r => r.ProductName)
        }).ThenBy(r => r.VariantId);

    /// <summary>
    /// One stock list row before paging; a class with settable properties so EF can filter and sort on it in SQL
    /// </summary>
    private sealed class StockListRow
    {
        public Guid VariantId { get; init; }
        public Guid ProductId { get; init; }
        public string? ProductName { get; init; }
        public string Barcode { get; init; } = null!;
        public string? Size { get; init; }
        public string? Color { get; init; }
        public int QuantityOnHand { get; init; }
        public int QuantityReserved { get; init; }
        public int ReorderLevel { get; init; }
    }

    ///<inheritdoc />
    public Task<Guid?> GetVariantSupplierId(Guid productVariantId, CancellationToken cancellationToken)
        => context.ProductVariants
            .AsNoTracking()
            .Where(v => v.Id == productVariantId)
            .Select(v => v.Product.SupplierId)
            .FirstOrDefaultAsync(cancellationToken);
}
