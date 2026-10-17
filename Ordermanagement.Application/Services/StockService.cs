using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class StockService(IStockRepository repository) : IStockService
{
    ///<inheritdoc />
    public async Task<StockResponseDto> GetStock(Guid productVariantId, CancellationToken cancellationToken)
    {
        if (!await repository.VariantExists(productVariantId, cancellationToken))
            throw new NotFoundException("ProductVariant", productVariantId);

        return await repository.GetStock(productVariantId, cancellationToken)
            ?? new StockResponseDto(productVariantId, 0, 0, 0, 0);
    }

    ///<inheritdoc />
    public async Task<StockResponseDto> AdjustStock(Guid productVariantId, AdjustStockRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.QuantityChange == 0)
            throw new BusinessRuleException("QuantityChange cannot be 0.");

        if (!await repository.VariantExists(productVariantId, cancellationToken))
            throw new NotFoundException("ProductVariant", productVariantId);

        await repository.AdjustStock(productVariantId, requestDto.QuantityChange, requestDto.Type, null, null, null, requestDto.Note,
            requestDto.CreatedByUserId, cancellationToken);

        await repository.SaveChanges(cancellationToken);

        return await GetStock(productVariantId, cancellationToken);
    }

    ///<inheritdoc />
    public async Task<List<StockMovementResponseDto>> GetMovements(Guid productVariantId, CancellationToken cancellationToken)
    {
        if (!await repository.VariantExists(productVariantId, cancellationToken))
            throw new NotFoundException("ProductVariant", productVariantId);

        return await repository.GetMovements(productVariantId, cancellationToken);
    }
}
