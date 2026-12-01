using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class OrderRepository(BabyShopDbContext context) : IOrderRepository
{
    ///<inheritdoc />
    public Task<Cart?> GetCartForCheckout(Guid cartId, CancellationToken cancellationToken)
        => context.Carts
            .Include(c => c.Items).ThenInclude(i => i.ProductVariant).ThenInclude(v => v.Product).ThenInclude(p => p.ProductTranslations)
            .Include(c => c.Items).ThenInclude(i => i.ProductVariant).ThenInclude(v => v.Product).ThenInclude(p => p.ProductImages)
            .Include(c => c.Items).ThenInclude(i => i.ProductVariant).ThenInclude(v => v.StockItems)
            .Include(c => c.Items).ThenInclude(i => i.GiftListItem)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.Id == cartId, cancellationToken);

    ///<inheritdoc />
    public Task<ShippingMethod?> GetShippingMethod(Guid shippingMethodId, CancellationToken cancellationToken)
        => context.ShippingMethods
            .Include(s => s.Translations)
            .FirstOrDefaultAsync(s => s.Id == shippingMethodId, cancellationToken);

    ///<inheritdoc />
    public void AddOrder(Order order) => context.Orders.Add(order);

    ///<inheritdoc />
    public void RemoveCart(Cart cart) => context.Carts.Remove(cart);

    ///<inheritdoc />
    public Task<Order?> GetOrderWithItems(Guid orderId, CancellationToken cancellationToken)
        => context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
    
    ///<inheritdoc />
    public async Task<decimal> GetGrandTotalByDay(DateTime day,  Guid? supplierId, CancellationToken cancellationToken)
    {
        var paidThatDay = context.Orders
            .AsNoTracking()
            .Where(data => data.CreatedAt.Date == day && data.PaymentStatus == OrderPaymentStatus.Paid);

        // A supplier's sales are its own lines, not the whole orders they are part of
        if (supplierId is not null)
            return await paidThatDay
                .SelectMany(o => o.Items)
                .Where(i => i.ProductVariant != null && i.ProductVariant.Product.SupplierId == supplierId)
                .SumAsync(i => i.LineTotal, cancellationToken);

        return await paidThatDay.SumAsync(k => k.GrandTotal, cancellationToken);
    }

    ///<inheritdoc />
    public Task<OrderResponseDto?> GetOrderById(Guid orderId, CancellationToken cancellationToken)
        => context.Orders
            .AsNoTracking()
            .Where(o => o.Id == orderId)
            .Select(o => new OrderResponseDto(
                o.Id,
                o.OrderNumber,
                o.UserId,
                o.Email,
                o.Language,
                o.Status,
                o.PaymentStatus,
                o.FulfillmentStatus,
                o.Currency,
                o.Subtotal,
                o.DiscountTotal,
                o.ShippingTotal,
                o.TaxTotal,
                o.GrandTotal,
                o.VoucherTotal,
                o.AmountDue,
                o.ShippingMethodName,
                new OrderAddressDto(o.ShippingAddress.FirstName, o.ShippingAddress.LastName, o.ShippingAddress.Company, o.ShippingAddress.Street,
                    o.ShippingAddress.HouseNumber, o.ShippingAddress.AddressLine2, o.ShippingAddress.PostalCode, o.ShippingAddress.City,
                    o.ShippingAddress.Canton, o.ShippingAddress.CountryCode, o.ShippingAddress.PhoneNumber),
                new OrderAddressDto(o.BillingAddress.FirstName, o.BillingAddress.LastName, o.BillingAddress.Company, o.BillingAddress.Street,
                    o.BillingAddress.HouseNumber, o.BillingAddress.AddressLine2, o.BillingAddress.PostalCode, o.BillingAddress.City,
                    o.BillingAddress.Canton, o.BillingAddress.CountryCode, o.BillingAddress.PhoneNumber),
                o.IsGift,
                o.GiftMessage,
                o.CustomerNote,
                o.PlacedAt,
                o.CancelledAt,
                o.Items
                    .Select(i => new OrderItemResponseDto(i.Id, i.ProductVariantId, i.ProductName, i.VariantName, i.Sku, i.ImageUrl, i.UnitPrice,
                        i.Quantity, i.DiscountAmount, i.VatRate, i.TaxAmount, i.LineTotal))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public async Task<PagedResponse<OrderListItemResponseDto>> GetOrders(Guid? userId, OrderStatus? status, DateTime? startTime, DateTime? endTime,
        int page, int pageSize, Guid? supplierId, CancellationToken cancellationToken)
    {
        var query = context.Orders.AsNoTracking();

        if (userId is not null)
            query = query.Where(o => o.UserId == userId);

        // A supplier sees the orders holding at least one of its products
        if (supplierId is not null)
            query = query.Where(o => o.Items.Any(i => i.ProductVariant != null && i.ProductVariant.Product.SupplierId == supplierId));

        if (status is not null)
            query = query.Where(o => o.Status == status);

        if (startTime.HasValue)
        {
            var start = startTime.Value.ToUniversalTime();

            query = query.Where(o => o.CreatedAt >= start);
        }

        if (endTime.HasValue)
        {
            var end = endTime.Value.ToUniversalTime();

            query = query.Where(o => o.CreatedAt < end);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OrderListItemResponseDto(o.Id, o.OrderNumber, o.Status, o.PaymentStatus, o.FulfillmentStatus, o.Currency, o.GrandTotal,
                o.PlacedAt, o.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResponse<OrderListItemResponseDto>(items, page, pageSize, totalCount);
    }

    ///<inheritdoc />
    public Task<List<OrderStatusHistoryResponseDto>> GetStatusHistory(Guid orderId, CancellationToken cancellationToken)
        => context.OrderStatusHistory
            .AsNoTracking()
            .Where(h => h.OrderId == orderId)
            .OrderBy(h => h.CreatedAt)
            .Select(h => new OrderStatusHistoryResponseDto(h.Id, h.FromStatus, h.ToStatus, h.Note, h.ChangedByUserId, h.CreatedAt))
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public async Task<int> GetNumberOfOrders(Guid? supplierId, CancellationToken cancellationToken)
    {
        return await context.Orders
            .AsNoTracking()
            .Where(data => data.Status == OrderStatus.Placed)
            .Where(o => supplierId == null || o.Items.Any(i => i.ProductVariant != null && i.ProductVariant.Product.SupplierId == supplierId))
            .CountAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);

    ///<inheritdoc />
    public Task<bool> HasSupplierItems(Guid orderId, Guid supplierId, CancellationToken cancellationToken)
        => context.Orders
            .AsNoTracking()
            .Where(o => o.Id == orderId)
            .SelectMany(o => o.Items)
            .AnyAsync(i => i.ProductVariant != null && i.ProductVariant.Product.SupplierId == supplierId, cancellationToken);
}
