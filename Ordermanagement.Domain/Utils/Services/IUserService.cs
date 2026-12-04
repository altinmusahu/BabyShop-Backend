using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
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
    /// Registers a User with email and password
    /// </summary>
    Task<CreatedResponseDto> CreateUser(RegisterUserRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Checks email and password and returns an access token
    /// </summary>
    Task<LoginResponseDto> Login(LoginRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Signs in with a Google ID token. Finds the User by their Google account, otherwise links the account with the same
    /// verified email, otherwise creates a Customer. Returns an access token
    /// </summary>
    Task<LoginResponseDto> LoginWithGoogle(GoogleLoginRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Login By Admin Panel
    /// </summary>
    /// <param name="requestDto">request dto</param>
    /// <param name="cancellationToken">cancellation token</param>
    /// <returns><seealso cref="LoginResponseDto"/></returns>
    Task<LoginResponseDto> LoginByAdminPanel(LoginRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Signup as staff
    /// </summary>
    /// <param name="requestDto"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<LoginResponseDto> SignupAsStaff(SignupAsStaffRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a User by id
    /// </summary>
    Task<UserResponseDto> GetUserById(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one page of Users for the admin user list. Deleted users are never listed
    /// </summary>
    /// <param name="search">Case-insensitive search on email, first name, last name, full name or phone, optional</param>
    /// <param name="role">Role filter, optional (e.g. Customer)</param>
    /// <param name="status">Status filter, optional</param>
    /// <param name="sort">"name|email|created|lastlogin" + "-asc|-desc", optional; newest first by default</param>
    /// <param name="page">Page, starting at 1</param>
    /// <param name="pageSize">Page size, 1 to 100</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns><seealso cref="PagedResponse{T}"/> of <seealso cref="UserListItemResponseDto"/></returns>
    Task<PagedResponse<UserListItemResponseDto>> GetUsers(string? search, UserRole? role, UserStatus? status, string? sort, int page, int pageSize,
        Guid? supplierId, CancellationToken cancellationToken);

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
