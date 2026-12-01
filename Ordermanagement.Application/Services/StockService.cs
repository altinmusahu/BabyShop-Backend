using BabyShop.Domain.Pagination;
using BabyShop.Domain.Utils;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class StockService(IStockRepository repository) : IStockService
{
    private const int MaxPageSize = 100;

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

    ///<inheritdoc />
    public Task<PagedResponse<StockListItemResponseDto>> GetStockList(string language, string view, string? search, string? sort, int page,
        int pageSize, Guid? supplierId, CancellationToken cancellationToken)
    {
        if (!StockListViews.Values.Contains(view))
            throw new BusinessRuleException($"View must be one of: {string.Join(", ", StockListViews.Values)}.");

        if (page < 1)
            throw new BusinessRuleException("Page must be 1 or higher.");

        if (pageSize is < 1 or > MaxPageSize)
            throw new BusinessRuleException($"PageSize must be between 1 and {MaxPageSize}.");

        return repository.GetStockList(language, view, search, sort, page, pageSize, supplierId, cancellationToken);
    }

    ///<inheritdoc />
    public Task<Guid?> GetVariantSupplierId(Guid productVariantId, CancellationToken cancellationToken)
        => repository.GetVariantSupplierId(productVariantId, cancellationToken);
}
