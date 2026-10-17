using BabyShop.Domain.Entities;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class GiftListRepository(BabyShopDbContext context) : IGiftListRepository
{
    ///<inheritdoc />
    public async Task CreateGiftList(GiftList giftList, CancellationToken cancellationToken)
    {
        await context.GiftLists.AddAsync(giftList, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public async Task CreateGiftListItem(GiftListItem giftListItem, CancellationToken cancellationToken)
    {
        await context.GiftListItems.AddAsync(giftListItem, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<bool> UserExists(Guid userId, CancellationToken cancellationToken)
        => context.Users.AnyAsync(u => u.Id == userId && !u.IsDeleted, cancellationToken);

    ///<inheritdoc />
    public Task<bool> AddressBelongsToUser(Guid addressId, Guid userId, CancellationToken cancellationToken)
        => context.Addresses.AnyAsync(a => a.Id == addressId && a.UserId == userId, cancellationToken);

    ///<inheritdoc />
    public Task<bool> ShareCodeExists(string shareCode, CancellationToken cancellationToken)
        => context.GiftLists.AnyAsync(g => g.ShareCode == shareCode, cancellationToken);

    ///<inheritdoc />
    public Task<bool> GiftListExists(Guid giftListId, CancellationToken cancellationToken)
        => context.GiftLists.AnyAsync(g => g.Id == giftListId, cancellationToken);

    ///<inheritdoc />
    public Task<bool> VariantExists(Guid productVariantId, CancellationToken cancellationToken)
        => context.ProductVariants.AnyAsync(v => v.Id == productVariantId, cancellationToken);

    ///<inheritdoc />
    public Task<GiftListResponseDto?> GetGiftListById(Guid giftListId, CancellationToken cancellationToken)
        => Project(context.GiftLists.AsNoTracking().Where(g => g.Id == giftListId)).FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public Task<GiftListResponseDto?> GetGiftListByShareCode(string shareCode, CancellationToken cancellationToken)
        => Project(context.GiftLists.AsNoTracking().Where(g => g.ShareCode == shareCode)).FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public Task<List<GiftListResponseDto>> GetGiftListsForUser(Guid userId, CancellationToken cancellationToken)
        => Project(context.GiftLists.AsNoTracking().Where(g => g.OwnerUserId == userId).OrderByDescending(g => g.CreatedAt))
            .ToListAsync(cancellationToken);

    private static IQueryable<GiftListResponseDto> Project(IQueryable<GiftList> query)
        => query.Select(g => new GiftListResponseDto(g.Id, g.OwnerUserId, g.Title, g.Message, g.ShareCode, g.EventDate, g.Visibility, g.IsActive,
            g.Items
                .OrderBy(i => i.Priority)
                .Select(i => new GiftListItemResponseDto(i.Id, i.ProductVariantId, i.QuantityWanted, i.QuantityPurchased, i.Priority, i.Note))
                .ToList()));
}
