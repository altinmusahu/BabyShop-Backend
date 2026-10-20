using BabyShop.Domain.Entities;
using BabyShop.Domain.Utils.Repositories;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class UserRepository(BabyShopDbContext context, ILogger<User> logger) : IUserRepository
{
    ///<inheritdoc />
    public async Task CreateUser(User user, CancellationToken cancellationToken)
    {
        try
        {
            await context.Users.AddAsync(user, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "User registration failed");
            throw;
        }

    }

    ///<inheritdoc />
    public Task<bool> EmailExists(string normalizedEmail, CancellationToken cancellationToken)
        => context.Users.AnyAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);

    ///<inheritdoc />
    public Task<bool> UserExists(Guid userId, CancellationToken cancellationToken)
        => context.Users.AnyAsync(u => u.Id == userId && !u.IsDeleted, cancellationToken);

    ///<inheritdoc />
    public Task<UserResponseDto?> GetUserById(Guid userId, CancellationToken cancellationToken)
        => context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId && !u.IsDeleted)
            .Select(u => new UserResponseDto(u.Id, u.Email, u.EmailConfirmed, u.FirstName, u.LastName, u.PhoneNumber, u.PreferredLanguage, u.Role,
                u.Status, u.MarketingConsent, u.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public Task<User> GetUserByPredicate(ExpressionStarter<User> predicate, CancellationToken cancellationToken)
    {
        return context.Users
            .AsNoTracking()
            .Where(predicate)
            .FirstOrDefaultAsync();
    }

    ///<inheritdoc />
    public Task<User?> GetUser(Guid userId, CancellationToken cancellationToken)
        => context.Users.FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted, cancellationToken);

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);

    ///<inheritdoc />
    public async Task CreateAddress(Address address, CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        if (address.IsDefaultShipping)
            await context.Addresses
                .Where(a => a.UserId == address.UserId && a.IsDefaultShipping)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsDefaultShipping, false), cancellationToken);

        if (address.IsDefaultBilling)
            await context.Addresses
                .Where(a => a.UserId == address.UserId && a.IsDefaultBilling)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsDefaultBilling, false), cancellationToken);

        await context.Addresses.AddAsync(address, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<List<AddressResponseDto>> GetAddresses(Guid userId, CancellationToken cancellationToken)
        => context.Addresses
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefaultShipping)
            .ThenBy(a => a.CreatedAt)
            .Select(a => new AddressResponseDto(a.Id, a.Label, a.FirstName, a.LastName, a.Company, a.Street, a.HouseNumber, a.AddressLine2,
                a.PostalCode, a.City, a.Canton, a.CountryCode, a.PhoneNumber, a.IsDefaultShipping, a.IsDefaultBilling))
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public async Task CreateChildProfile(ChildProfile childProfile, CancellationToken cancellationToken)
    {
        await context.ChildProfiles.AddAsync(childProfile, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<List<ChildProfileResponseDto>> GetChildProfiles(Guid userId, CancellationToken cancellationToken)
        => context.ChildProfiles
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new ChildProfileResponseDto(c.Id, c.Nickname, c.DueDate, c.BirthDate))
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task<bool> ProductExists(Guid productId, CancellationToken cancellationToken)
        => context.Products.AnyAsync(p => p.Id == productId, cancellationToken);

    ///<inheritdoc />
    public Task<WishlistItem?> GetWishlistItem(Guid userId, Guid productId, CancellationToken cancellationToken)
        => context.WishlistItems.FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId, cancellationToken);

    ///<inheritdoc />
    public async Task CreateWishlistItem(WishlistItem wishlistItem, CancellationToken cancellationToken)
    {
        await context.WishlistItems.AddAsync(wishlistItem, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public async Task DeleteWishlistItem(WishlistItem wishlistItem, CancellationToken cancellationToken)
    {
        context.WishlistItems.Remove(wishlistItem);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<List<WishlistItemResponseDto>> GetWishlist(Guid userId, CancellationToken cancellationToken)
        => context.WishlistItems
            .AsNoTracking()
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.CreatedAt)
            .Select(w => new WishlistItemResponseDto(w.Id, w.ProductId, w.CreatedAt))
            .ToListAsync(cancellationToken);
}
