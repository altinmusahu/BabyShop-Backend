using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IUserService
{
    /// <summary>
    /// Registers a User with email and password
    /// </summary>
    Task<CreatedResponseDto> Register(RegisterUserRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Checks email and password and returns an access token
    /// </summary>
    Task<LoginResponseDto> Login(LoginRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Login By Admin Panel
    /// </summary>
    /// <param name="requestDto">request dto</param>
    /// <param name="cancellationToken">cancellation token</param>
    /// <returns><seealso cref="LoginResponseDto"/></returns>
    Task<LoginResponseDto> LoginByAdminPanel(LoginRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a User by id
    /// </summary>
    Task<UserResponseDto> GetUserById(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Changes the Role of a User (takes effect at their next login)
    /// </summary>
    Task ChangeRole(Guid userId, ChangeUserRoleRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Adds an Address to a User
    /// </summary>
    Task<CreatedResponseDto> AddAddress(Guid userId, CreateAddressRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the Addresses of a User
    /// </summary>
    Task<List<AddressResponseDto>> GetAddresses(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a Child Profile to a User
    /// </summary>
    Task<CreatedResponseDto> AddChildProfile(Guid userId, CreateChildProfileRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the Child Profiles of a User
    /// </summary>
    Task<List<ChildProfileResponseDto>> GetChildProfiles(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a Product to the Wishlist of a User (does nothing if it is already there)
    /// </summary>
    Task AddToWishlist(Guid userId, AddWishlistItemRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Removes a Product from the Wishlist of a User
    /// </summary>
    Task RemoveFromWishlist(Guid userId, Guid productId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the Wishlist of a User
    /// </summary>
    Task<List<WishlistItemResponseDto>> GetWishlist(Guid userId, CancellationToken cancellationToken);
}
