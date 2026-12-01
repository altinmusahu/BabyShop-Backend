using System.Globalization;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class ReturnRepository(BabyShopDbContext context) : IReturnRepository
{
    ///<inheritdoc />
    public Task<Order?> GetOrderWithItems(Guid orderId, CancellationToken cancellationToken)
        => context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

    ///<inheritdoc />
    public async Task CreateReturn(ReturnRequest returnRequest, CancellationToken cancellationToken)
    {
        await context.ReturnRequests.AddAsync(returnRequest, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<ReturnRequest?> GetReturnWithItems(Guid returnRequestId, CancellationToken cancellationToken)
        => context.ReturnRequests
            .Include(r => r.Items).ThenInclude(i => i.OrderItem)
            .FirstOrDefaultAsync(r => r.Id == returnRequestId, cancellationToken);

    ///<inheritdoc />
    public Task<ReturnRequestResponseDto?> GetReturnById(Guid returnRequestId, CancellationToken cancellationToken)
        => Project(context.ReturnRequests.AsNoTracking().Where(r => r.Id == returnRequestId)).FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public Task<List<ReturnRequestResponseDto>> GetReturnsForOrder(Guid orderId, CancellationToken cancellationToken)
        => Project(context.ReturnRequests.AsNoTracking().Where(r => r.OrderId == orderId).OrderByDescending(r => r.CreatedAt))
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public async Task<PagedResponse<ReturnListItemResponseDto>> GetReturns(ReturnStatus? status, string? search, int page, int pageSize,
        Guid? supplierId, CancellationToken cancellationToken)
    {
        var query = context.ReturnRequests.AsNoTracking();

        if (status is not null)
            query = query.Where(r => r.Status == status);

        // A supplier sees the returns of orders holding at least one of its products
        if (supplierId is not null)
            query = query.Where(r => r.Order.Items.Any(i => i.ProductVariant != null && i.ProductVariant.Product.SupplierId == supplierId));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            var pattern = LikePattern.Contains(term);

            // A whole number can be a return number or an order number; anything else can only match the email
            query = long.TryParse(term, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
                ? query.Where(r => r.Number == number || r.Order.OrderNumber == number
                    || EF.Functions.ILike(r.Order.Email, pattern, LikePattern.EscapeCharacter))
                : query.Where(r => EF.Functions.ILike(r.Order.Email, pattern, LikePattern.EscapeCharacter));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .ThenBy(r => r.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new ReturnListItemResponseDto(r.Id, r.Number, r.OrderId, r.Order.OrderNumber,
                r.Order.ShippingAddress.FirstName + " " + r.Order.ShippingAddress.LastName, r.Order.Email, r.Status, r.Resolution,
                r.Items.Sum(i => i.Quantity), r.ApprovedAmount, r.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResponse<ReturnListItemResponseDto>(items, page, pageSize, totalCount);
    }

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);

    private static IQueryable<ReturnRequestResponseDto> Project(IQueryable<ReturnRequest> query)
        => query.Select(r => new ReturnRequestResponseDto(r.Id, r.Number, r.OrderId, r.Status, r.Resolution, r.CustomerComment, r.StaffNote,
            r.ApprovedAmount, r.StoreCreditVoucherId, r.ReceivedAt, r.CreatedAt,
            r.Items.Select(i => new ReturnItemResponseDto(i.Id, i.OrderItemId, i.Quantity, i.Reason, i.Restock)).ToList()));
}
