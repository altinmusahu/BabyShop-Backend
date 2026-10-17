using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IShippingMethodService
{
    /// <summary>
    /// Creates a Shipping Method with its translations
    /// </summary>
    Task<CreatedResponseDto> CreateShippingMethod(CreateShippingMethodRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the active Shipping Methods in a language
    /// </summary>
    Task<List<ShippingMethodResponseDto>> GetShippingMethods(string language, CancellationToken cancellationToken);
}
