using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
using LinqKit;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IUserRepository
{
    /// <summary>
    /// Creates a User in database
    /// </summary>
    Task CreateUser(User user, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a User with this normalized email exists
    /// </summary>
    Task<bool> EmailExists(string normalizedEmail, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a User exists
    /// </summary>
    Task<bool> UserExists(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a User by id, or null
    /// </summary>
    Task<UserResponseDto?> GetUserById(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns one page of the not deleted Users, filtered, searched and sorted in the database
    /// </summary>
    /// <param name="search">Case-insensitive search on email, first name, last name, full name or phone, optional</param>
    /// <param name="role">Role filter, optional</param>
    /// <param name="status">Status filter, optional</param>
    /// <param name="sort">"name|email|created|lastlogin" + "-asc|-desc"; anything else sorts newest first</param>
    /// <param name="page">Page, starting at 1</param>
    /// <param name="pageSize">Page size</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    Task<PagedResponse<UserListItemResponseDto>> GetUsers(string? search, UserRole? role, UserStatus? status, string? sort, int page, int pageSize,
        Guid? supplierId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a tracked User that is not deleted by normalized email, or null
    /// </summary>
    Task<User> GetUserByPredicate(ExpressionStarter<User> predicate, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a tracked User that is not deleted and signs in with this external login, or null
    /// </summary>
    Task<User?> GetUserByExternalLogin(ExternalLoginProvider provider, string providerKey, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a tracked User that is not deleted for changes, or null
    /// </summary>
    Task<User?> GetUser(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);

    /// <summary>
    /// Creates an Address. Clears the user's other default flags first when the new one is a default
    /// </summary>
    Task CreateAddress(Address address, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the Addresses of a User
    /// </summary>
    Task<List<AddressResponseDto>> GetAddresses(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a Child Profile in database
    /// </summary>
    Task CreateChildProfile(ChildProfile childProfile, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the Child Profiles of a User
    /// </summary>
    Task<List<ChildProfileResponseDto>> GetChildProfiles(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a Product exists
    /// </summary>
    Task<bool> ProductExists(Guid productId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a Wishlist Item of a User for a Product, or null
    /// </summary>
    Task<WishlistItem?> GetWishlistItem(Guid userId, Guid productId, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a Wishlist Item in database
    /// </summary>
    Task CreateWishlistItem(WishlistItem wishlistItem, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a Wishlist Item from database
    /// </summary>
    Task DeleteWishlistItem(WishlistItem wishlistItem, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the Wishlist of a User, newest first
    /// </summary>
    Task<List<WishlistItemResponseDto>> GetWishlist(Guid userId, CancellationToken cancellationToken);
}
