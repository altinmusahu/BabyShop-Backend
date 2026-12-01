using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class ReturnService(IReturnRepository repository, IStockRepository stockRepository) : IReturnService
{
    private const int MaxPageSize = 100;

    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreateReturn(CreateReturnRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.Items.Count == 0)
            throw new BusinessRuleException("A return needs at least one item.");

        var order = await repository.GetOrderWithItems(requestDto.OrderId, cancellationToken)
            ?? throw new NotFoundException(nameof(Order), requestDto.OrderId);

        if (order.Status is OrderStatus.Pending or OrderStatus.Cancelled)
            throw new BusinessRuleException($"A {order.Status} order cannot be returned.");

        var returnRequest = ReturnRequest.Create(order.Id, requestDto.Resolution, requestDto.CustomerComment);

        foreach (var item in requestDto.Items)
        {
            var orderItem = order.Items.FirstOrDefault(i => i.Id == item.OrderItemId)
                ?? throw new BusinessRuleException($"Order item '{item.OrderItemId}' is not part of this order.");

            if (item.Quantity <= 0 || item.Quantity > orderItem.Quantity)
                throw new BusinessRuleException($"Quantity for '{orderItem.ProductName}' must be between 1 and {orderItem.Quantity}.");

            returnRequest.AddItem(item.OrderItemId, item.Quantity, item.Reason, item.Restock);
        }

        await repository.CreateReturn(returnRequest, cancellationToken);

        return new CreatedResponseDto(returnRequest.Id);
    }

    ///<inheritdoc />
    public async Task<ReturnRequestResponseDto> GetReturnById(Guid returnRequestId, CancellationToken cancellationToken)
        => await repository.GetReturnById(returnRequestId, cancellationToken) ?? throw new NotFoundException(nameof(ReturnRequest), returnRequestId);

    ///<inheritdoc />
    public Task<List<ReturnRequestResponseDto>> GetReturnsForOrder(Guid orderId, CancellationToken cancellationToken)
        => repository.GetReturnsForOrder(orderId, cancellationToken);

    ///<inheritdoc />
    public Task<PagedResponse<ReturnListItemResponseDto>> GetReturns(ReturnStatus? status, string? search, int page, int pageSize,
        Guid? supplierId, CancellationToken cancellationToken)
    {
        if (page < 1)
            throw new BusinessRuleException("Page must be 1 or higher.");

        if (pageSize is < 1 or > MaxPageSize)
            throw new BusinessRuleException($"PageSize must be between 1 and {MaxPageSize}.");

        return repository.GetReturns(status, search, page, pageSize, supplierId, cancellationToken);
    }

    ///<inheritdoc />
    public async Task UpdateStatus(Guid returnRequestId, UpdateReturnStatusRequestDto requestDto, CancellationToken cancellationToken)
    {
        var returnRequest = await repository.GetReturnWithItems(returnRequestId, cancellationToken)
            ?? throw new NotFoundException(nameof(ReturnRequest), returnRequestId);

        var wasReceived = returnRequest.Status is ReturnStatus.Received or ReturnStatus.Completed;

        returnRequest.UpdateStatus(requestDto.Status, requestDto.ApprovedAmount, requestDto.StaffNote);

        // Put the restock items back into stock once, when the parcel arrives
        if (requestDto.Status == ReturnStatus.Received && !wasReceived)
        {
            foreach (var item in returnRequest.Items.Where(i => i.Restock && i.OrderItem.ProductVariantId is not null))
                await stockRepository.AdjustStock(item.OrderItem.ProductVariantId!.Value, item.Quantity, StockMovementType.Return, null, null,
                    returnRequest.Id, $"Return {returnRequest.Number}", null, cancellationToken);
        }

        await repository.SaveChanges(cancellationToken);
    }
}
