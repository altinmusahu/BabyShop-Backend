using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class GiftListService(IGiftListRepository repository) : IGiftListService
{
    private const int ShareCodeLength = 10;

    ///<inheritdoc />
    public async Task<GiftListResponseDto> CreateGiftList(CreateGiftListRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (!await repository.UserExists(requestDto.OwnerUserId, cancellationToken))
            throw new NotFoundException(nameof(User), requestDto.OwnerUserId);

        if (requestDto.ShippingAddressId is not null
            && !await repository.AddressBelongsToUser(requestDto.ShippingAddressId.Value, requestDto.OwnerUserId, cancellationToken))
            throw new BusinessRuleException("The shipping address does not belong to this user.");

        string shareCode;
        do
        {
            shareCode = CodeGenerator.Generate(ShareCodeLength);
        }
        while (await repository.ShareCodeExists(shareCode, cancellationToken));

        var giftList = GiftList.Create(requestDto.OwnerUserId, requestDto.Title, requestDto.Message, shareCode, requestDto.EventDate,
            requestDto.Visibility, requestDto.ShippingAddressId);

        await repository.CreateGiftList(giftList, cancellationToken);

        return await GetGiftListById(giftList.Id, cancellationToken);
    }

    ///<inheritdoc />
    public async Task<GiftListResponseDto> GetGiftListById(Guid giftListId, CancellationToken cancellationToken)
        => await repository.GetGiftListById(giftListId, cancellationToken) ?? throw new NotFoundException(nameof(GiftList), giftListId);

    ///<inheritdoc />
    public async Task<GiftListResponseDto> GetGiftListByShareCode(string shareCode, CancellationToken cancellationToken)
    {
        var giftList = await repository.GetGiftListByShareCode(shareCode.ToUpperInvariant(), cancellationToken);

        if (giftList is null || giftList.Visibility == GiftListVisibility.Private || !giftList.IsActive)
            throw new NotFoundException(nameof(GiftList), shareCode);

        return giftList;
    }

    ///<inheritdoc />
    public Task<List<GiftListResponseDto>> GetGiftListsForUser(Guid userId, CancellationToken cancellationToken)
        => repository.GetGiftListsForUser(userId, cancellationToken);

    ///<inheritdoc />
    public async Task<CreatedResponseDto> AddItem(Guid giftListId, AddGiftListItemRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.QuantityWanted <= 0)
            throw new BusinessRuleException("QuantityWanted must be above 0.");

        if (!await repository.GiftListExists(giftListId, cancellationToken))
            throw new NotFoundException(nameof(GiftList), giftListId);

        if (!await repository.VariantExists(requestDto.ProductVariantId, cancellationToken))
            throw new NotFoundException("ProductVariant", requestDto.ProductVariantId);

        var item = GiftListItem.Create(giftListId, requestDto.ProductVariantId, requestDto.QuantityWanted, requestDto.Priority, requestDto.Note);

        await repository.CreateGiftListItem(item, cancellationToken);

        return new CreatedResponseDto(item.Id);
    }
}
