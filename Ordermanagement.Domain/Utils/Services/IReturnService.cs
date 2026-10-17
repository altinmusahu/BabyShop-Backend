using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IReturnService
{
    /// <summary>
    /// Creates a Return Request for items of an Order
    /// </summary>
    Task<CreatedResponseDto> CreateReturn(CreateReturnRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a Return Request by id
    /// </summary>
    Task<ReturnRequestResponseDto> GetReturnById(Guid returnRequestId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the Return Requests of an Order
    /// </summary>
    Task<List<ReturnRequestResponseDto>> GetReturnsForOrder(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Changes the status of a Return Request. Receiving it puts the restock items back into stock
    /// </summary>
    Task UpdateStatus(Guid returnRequestId, UpdateReturnStatusRequestDto requestDto, CancellationToken cancellationToken);
}
