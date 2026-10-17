using BabyShop.Domain.Entities;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class ShippingMethodService(IShippingMethodRepository repository) : IShippingMethodService
{
    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreateShippingMethod(CreateShippingMethodRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.Translations.Count == 0)
            throw new BusinessRuleException("A shipping method needs at least one translation.");

        if (requestDto.Price < 0 || requestDto.MinDeliveryDays < 0 || requestDto.MaxDeliveryDays < requestDto.MinDeliveryDays)
            throw new BusinessRuleException("Price and delivery days cannot be negative, and MaxDeliveryDays must not be less than MinDeliveryDays.");

        var code = requestDto.Code.Trim();

        if (await repository.CodeExists(code, cancellationToken))
            throw new BusinessRuleException($"Shipping method code '{code}' is already used.");

        var shippingMethod = ShippingMethod.Create(code, requestDto.Carrier, requestDto.Price, requestDto.FreeShippingThreshold,
            requestDto.MinDeliveryDays, requestDto.MaxDeliveryDays, requestDto.SortOrder);

        foreach (var translation in requestDto.Translations)
            shippingMethod.AddTranslation(translation.Language, translation.Name, translation.Description);

        await repository.CreateShippingMethod(shippingMethod, cancellationToken);

        return new CreatedResponseDto(shippingMethod.Id);
    }

    ///<inheritdoc />
    public Task<List<ShippingMethodResponseDto>> GetShippingMethods(string language, CancellationToken cancellationToken)
        => repository.GetShippingMethods(language, cancellationToken);
}
