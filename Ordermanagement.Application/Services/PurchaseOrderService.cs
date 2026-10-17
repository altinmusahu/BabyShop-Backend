using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class PurchaseOrderService(IPurchaseOrderRepository repository, IStockRepository stockRepository) : IPurchaseOrderService
{
    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreatePurchaseOrder(CreatePurchaseOrderRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.Lines.Count == 0)
            throw new BusinessRuleException("A purchase order needs at least one line.");

        if (requestDto.Lines.Any(l => l.QuantityOrdered <= 0 || l.UnitCost < 0))
            throw new BusinessRuleException("Each line needs a quantity above 0 and a unit cost of 0 or more.");

        if (!await repository.SupplierExists(requestDto.SupplierId, cancellationToken))
            throw new NotFoundException(nameof(Supplier), requestDto.SupplierId);

        var variantIds = requestDto.Lines.Select(l => l.ProductVariantId).Distinct().ToList();
        var existingIds = await repository.GetExistingVariantIds(variantIds, cancellationToken);
        var missingId = variantIds.Except(existingIds).FirstOrDefault();

        if (missingId != Guid.Empty)
            throw new NotFoundException("ProductVariant", missingId);

        var purchaseOrder = PurchaseOrder.Create(requestDto.SupplierId, requestDto.Currency, requestDto.ExpectedDate, requestDto.Notes,
            requestDto.CreatedByUserId);

        foreach (var line in requestDto.Lines)
            purchaseOrder.AddLine(line.ProductVariantId, line.QuantityOrdered, line.UnitCost);

        await repository.CreatePurchaseOrder(purchaseOrder, cancellationToken);

        return new CreatedResponseDto(purchaseOrder.Id);
    }

    ///<inheritdoc />
    public Task<List<PurchaseOrderResponseDto>> GetPurchaseOrders(Guid? supplierId, PurchaseOrderStatus? status, CancellationToken cancellationToken)
        => repository.GetPurchaseOrders(supplierId, status, cancellationToken);

    ///<inheritdoc />
    public async Task<PurchaseOrderResponseDto> GetPurchaseOrderById(Guid purchaseOrderId, CancellationToken cancellationToken)
        => await repository.GetPurchaseOrderById(purchaseOrderId, cancellationToken)
            ?? throw new NotFoundException(nameof(PurchaseOrder), purchaseOrderId);

    ///<inheritdoc />
    public async Task MarkOrdered(Guid purchaseOrderId, CancellationToken cancellationToken)
    {
        var purchaseOrder = await repository.GetPurchaseOrderWithLines(purchaseOrderId, cancellationToken)
            ?? throw new NotFoundException(nameof(PurchaseOrder), purchaseOrderId);

        purchaseOrder.MarkOrdered();

        await repository.SaveChanges(cancellationToken);
    }

    ///<inheritdoc />
    public async Task Receive(Guid purchaseOrderId, Guid? receivedByUserId, CancellationToken cancellationToken)
    {
        var purchaseOrder = await repository.GetPurchaseOrderWithLines(purchaseOrderId, cancellationToken)
            ?? throw new NotFoundException(nameof(PurchaseOrder), purchaseOrderId);

        // What is still missing per line goes into the stock
        var toReceive = purchaseOrder.Lines
            .Select(l => (l.ProductVariantId, Quantity: l.QuantityOrdered - l.QuantityReceived))
            .Where(l => l.Quantity > 0)
            .ToList();

        purchaseOrder.MarkReceived();

        foreach (var (productVariantId, quantity) in toReceive)
            await stockRepository.AdjustStock(productVariantId, quantity, StockMovementType.PurchaseReceived, null, purchaseOrder.Id, null,
                $"Purchase order {purchaseOrder.Number}", receivedByUserId, cancellationToken);

        // Both repositories share the same DbContext, so this saves the order and the stock together
        await repository.SaveChanges(cancellationToken);
    }
}
