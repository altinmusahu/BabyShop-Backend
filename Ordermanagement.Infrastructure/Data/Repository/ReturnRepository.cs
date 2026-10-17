using BabyShop.Domain.Entities;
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
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);

    private static IQueryable<ReturnRequestResponseDto> Project(IQueryable<ReturnRequest> query)
        => query.Select(r => new ReturnRequestResponseDto(r.Id, r.Number, r.OrderId, r.Status, r.Resolution, r.CustomerComment, r.StaffNote,
            r.ApprovedAmount, r.StoreCreditVoucherId, r.ReceivedAt, r.CreatedAt,
            r.Items.Select(i => new ReturnItemResponseDto(i.Id, i.OrderItemId, i.Quantity, i.Reason, i.Restock)).ToList()));
}
