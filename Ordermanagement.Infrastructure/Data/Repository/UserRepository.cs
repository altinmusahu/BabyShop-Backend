using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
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
                u.Status, u.MarketingConsent, u.CreatedAt, u.SupplierId,
                u.ExternalLogins.Any(l => l.Provider == ExternalLoginProvider.Google)))
            .FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public async Task<PagedResponse<UserListItemResponseDto>> GetUsers(string? search, UserRole? role, UserStatus? status, string? sort, int page,
        int pageSize, Guid? supplierId, CancellationToken cancellationToken)
    {
        var query = context.Users.AsNoTracking().Where(u => !u.IsDeleted);

        if (role is not null)
            query = query.Where(u => u.Role == role);

        if (supplierId is not null)
            query = query.Where(u => u.SupplierId == supplierId);

        if (status is not null)
            query = query.Where(u => u.Status == status);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = LikePattern.Contains(search.Trim());

            // A missing phone number is NULL in SQL and never matches, so no null check is needed
            query = query.Where(u => EF.Functions.ILike(u.Email, pattern, LikePattern.EscapeCharacter)
                || EF.Functions.ILike(u.FirstName, pattern, LikePattern.EscapeCharacter)
                || EF.Functions.ILike(u.LastName, pattern, LikePattern.EscapeCharacter)
                || EF.Functions.ILike(u.FirstName + " " + u.LastName, pattern, LikePattern.EscapeCharacter)
                || EF.Functions.ILike(u.PhoneNumber!, pattern, LikePattern.EscapeCharacter));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await SortUsers(query, sort)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserListItemResponseDto(u.Id, u.Email, u.EmailConfirmed, u.FirstName, u.LastName, u.PhoneNumber, u.PreferredLanguage,
                u.Role, u.Status, u.MarketingConsent, u.CreatedAt, u.LastLoginAt, context.Orders.Count(o => o.UserId == u.Id), u.SupplierId, u.Supplier.Name))
            .ToListAsync(cancellationToken);

        return new PagedResponse<UserListItemResponseDto>(items, page, pageSize, totalCount);
    }

    /// <summary>
    /// Sorts the user list; the id is always the last key so paging is stable
    /// </summary>
    private static IQueryable<User> SortUsers(IQueryable<User> query, string? sort)
        => (sort switch
        {
            "name-asc" => query.OrderBy(u => u.LastName).ThenBy(u => u.FirstName),
            "name-desc" => query.OrderByDescending(u => u.LastName).ThenByDescending(u => u.FirstName),
            "email-asc" => query.OrderBy(u => u.Email),
            "email-desc" => query.OrderByDescending(u => u.Email),
            "created-asc" => query.OrderBy(u => u.CreatedAt),
            "lastlogin-asc" => query.OrderBy(u => u.LastLoginAt),
            "lastlogin-desc" => query.OrderByDescending(u => u.LastLoginAt),
            _ => query.OrderByDescending(u => u.CreatedAt)
        }).ThenBy(u => u.Id);

    ///<inheritdoc />
    public Task<User> GetUserByPredicate(ExpressionStarter<User> predicate, CancellationToken cancellationToken)
    {
        return context.Users
            .Where(predicate)
            .FirstOrDefaultAsync();
    }

    ///<inheritdoc />
    public Task<User?> GetUserByExternalLogin(ExternalLoginProvider provider, string providerKey, CancellationToken cancellationToken)
        => context.Users.FirstOrDefaultAsync(
            u => !u.IsDeleted && u.ExternalLogins.Any(l => l.Provider == provider && l.ProviderKey == providerKey), cancellationToken);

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
