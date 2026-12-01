using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using LinqKit;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class UserService(IUserRepository repository, IPasswordHasher passwordHasher, ITokenService tokenService) : IUserService
{
    private const int MinPasswordLength = 8;
    private const int MaxPageSize = 100;

    ///<inheritdoc />
    public async Task<CreatedResponseDto> Register(RegisterUserRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.Password.Length < MinPasswordLength)
            throw new BusinessRuleException($"Password must have at least {MinPasswordLength} characters.");

        var email = requestDto.Email.Trim();

        if (await repository.EmailExists(email.ToUpperInvariant(), cancellationToken))
            throw new BusinessRuleException("An account with this email already exists.");

        var user = User.Create(email, passwordHasher.Hash(requestDto.Password), requestDto.FirstName, requestDto.LastName, requestDto.PhoneNumber,
            requestDto.PreferredLanguage, requestDto.MarketingConsent);
        user.SetRole(UserRole.Customer);

        await repository.CreateUser(user, cancellationToken);

        return new CreatedResponseDto(user.Id);
    }

    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreateUser(RegisterUserRequestDto requestDto, CancellationToken cancellationToken)
    {
        var email = requestDto.Email.Trim();

        if (await repository.EmailExists(email.ToUpperInvariant(), cancellationToken))
        {
            throw new BusinessRuleException("An account with this email already exists.");
        }

        var user = User.Create(email, null, requestDto.FirstName, requestDto.LastName, requestDto.PhoneNumber,
                requestDto.PreferredLanguage, requestDto.MarketingConsent);

        if(requestDto.SupplierId != null)
        {
            user.SetSupplierId(requestDto.SupplierId.Value);
        }

        user.SetRole(UserRole.Staff);

        await repository.CreateUser(user, cancellationToken);
        return new CreatedResponseDto(user.Id);
    }

    ///<inheritdoc />
    public async Task<LoginResponseDto> Login(LoginRequestDto requestDto, CancellationToken cancellationToken)
    {
        var filter = PredicateBuilder.New<User>();

        filter = filter.And(u => u.NormalizedEmail == requestDto.Email.Trim().ToUpperInvariant());
        filter = filter.And(u => !u.IsDeleted);

        var user = await repository.GetUserByPredicate(filter, cancellationToken);

        if (user?.PasswordHash is null || !passwordHasher.Verify(requestDto.Password, user.PasswordHash))
            throw new UnauthorizedException("Wrong email or password.");

        if (user.Status != UserStatus.Active)
            throw new ForbiddenException("This account is suspended.");

        user.RecordLogin();
        await repository.SaveChanges(cancellationToken);

        return tokenService.CreateToken(user);
    }

    ///<inheritdoc />
    public async Task<LoginResponseDto> LoginByAdminPanel(LoginRequestDto requestDto, CancellationToken cancellationToken)
    {
        var filter = PredicateBuilder.New<User>();

        var normalizedEmail = requestDto.Email.Trim().ToUpperInvariant();

        filter = filter.And(u => u.NormalizedEmail == normalizedEmail);
        filter = filter.And(u => u.IsDeleted == false);
        // Compared as enums: Role.ToString() does not translate to SQL
        //filter = filter.And(u => u.Role == UserRole.Admin || u.Role == UserRole.Staff);

        var user = await repository.GetUserByPredicate(filter, cancellationToken)
            ?? throw new UnauthorizedException("Wrong email or password.");

        if (user.PasswordHash is null && user.LastLoginAt is null)
        {
            if (user.Status != UserStatus.Active)
                throw new ForbiddenException("This account is suspended.");

            return new LoginResponseDto("no-token", DateTimeOffset.UtcNow, user.Id, user.Role, user.SupplierId);

        } else
        {
            if (user?.PasswordHash is null || !passwordHasher.Verify(requestDto.Password, user.PasswordHash))
                throw new UnauthorizedException("Wrong email or password.");

            if (user.Status != UserStatus.Active)
                throw new ForbiddenException("This account is suspended.");

            user.RecordLogin();
            await repository.SaveChanges(cancellationToken);

            return tokenService.CreateToken(user);
        }
    }

    ///<inheritdoc />
    public async Task<LoginResponseDto> SignupAsStaff(SignupAsStaffRequestDto requestDto, CancellationToken cancellationToken)
    {
        var filter = PredicateBuilder.New<User>();

        filter = filter.And(u => u.Id == requestDto.UserId);
        filter = filter.And(u => !u.IsDeleted);
        filter = filter.And(u => u.Role == UserRole.Admin || u.Role == UserRole.Staff);

        var user = await repository.GetUserByPredicate(filter, cancellationToken)
            ?? throw new UnauthorizedException("This account does not exist.");

        // Only the very first password: otherwise anyone who knows an account's id could take it over
        if (user.PasswordHash is not null || user.LastLoginAt is not null)
            throw new BusinessRuleException("This account already has a password. Sign in with it.");

        if (user.Status != UserStatus.Active)
            throw new ForbiddenException("This account is suspended.");

        user.SetPasswordHash(passwordHasher.Hash(requestDto.Password));
        user.RecordLogin();

        await repository.SaveChanges(cancellationToken);

        return tokenService.CreateToken(user);
    }

    ///<inheritdoc />
    public async Task<UserResponseDto> GetUserById(Guid userId, CancellationToken cancellationToken)
        => await repository.GetUserById(userId, cancellationToken) ?? throw new NotFoundException(nameof(User), userId);

    ///<inheritdoc />
    public Task<PagedResponse<UserListItemResponseDto>> GetUsers(string? search, UserRole? role, UserStatus? status, string? sort, int page,
        int pageSize, Guid? supplierId, CancellationToken cancellationToken)
    {
        if (page < 1)
            throw new BusinessRuleException("Page must be 1 or higher.");

        if (pageSize is < 1 or > MaxPageSize)
            throw new BusinessRuleException($"PageSize must be between 1 and {MaxPageSize}.");

        return repository.GetUsers(search, role, status, sort, page, pageSize, supplierId, cancellationToken);
    }

    ///<inheritdoc />
    public async Task ChangeRole(Guid userId, ChangeUserRoleRequestDto requestDto, CancellationToken cancellationToken)
    {
        var user = await repository.GetUser(userId, cancellationToken) ?? throw new NotFoundException(nameof(User), userId);

        user.ChangeRole(requestDto.Role);

        await repository.SaveChanges(cancellationToken);
    }

    ///<inheritdoc />
    public async Task<CreatedResponseDto> AddAddress(Guid userId, CreateAddressRequestDto requestDto, CancellationToken cancellationToken)
    {
        await EnsureUserExists(userId, cancellationToken);

        var address = Address.Create(userId, requestDto.Label, requestDto.FirstName, requestDto.LastName, requestDto.Company, requestDto.Street,
            requestDto.HouseNumber, requestDto.AddressLine2, requestDto.PostalCode, requestDto.City, requestDto.Canton, requestDto.CountryCode,
            requestDto.PhoneNumber, requestDto.IsDefaultShipping, requestDto.IsDefaultBilling);

        await repository.CreateAddress(address, cancellationToken);

        return new CreatedResponseDto(address.Id);
    }

    ///<inheritdoc />
    public async Task<List<AddressResponseDto>> GetAddresses(Guid userId, CancellationToken cancellationToken)
    {
        await EnsureUserExists(userId, cancellationToken);

        return await repository.GetAddresses(userId, cancellationToken);
    }

    ///<inheritdoc />
    public async Task<CreatedResponseDto> AddChildProfile(Guid userId, CreateChildProfileRequestDto requestDto, CancellationToken cancellationToken)
    {
        await EnsureUserExists(userId, cancellationToken);

        var childProfile = ChildProfile.Create(userId, requestDto.Nickname, requestDto.DueDate, requestDto.BirthDate);

        await repository.CreateChildProfile(childProfile, cancellationToken);

        return new CreatedResponseDto(childProfile.Id);
    }

    ///<inheritdoc />
    public async Task<List<ChildProfileResponseDto>> GetChildProfiles(Guid userId, CancellationToken cancellationToken)
    {
        await EnsureUserExists(userId, cancellationToken);

        return await repository.GetChildProfiles(userId, cancellationToken);
    }

    ///<inheritdoc />
    public async Task AddToWishlist(Guid userId, AddWishlistItemRequestDto requestDto, CancellationToken cancellationToken)
    {
        await EnsureUserExists(userId, cancellationToken);

        if (!await repository.ProductExists(requestDto.ProductId, cancellationToken))
            throw new NotFoundException(nameof(Product), requestDto.ProductId);

        if (await repository.GetWishlistItem(userId, requestDto.ProductId, cancellationToken) is not null)
            return;

        await repository.CreateWishlistItem(WishlistItem.Create(userId, requestDto.ProductId), cancellationToken);
    }

    ///<inheritdoc />
    public async Task RemoveFromWishlist(Guid userId, Guid productId, CancellationToken cancellationToken)
    {
        var wishlistItem = await repository.GetWishlistItem(userId, productId, cancellationToken)
            ?? throw new NotFoundException(nameof(WishlistItem), productId);

        await repository.DeleteWishlistItem(wishlistItem, cancellationToken);
    }

    ///<inheritdoc />
    public async Task<List<WishlistItemResponseDto>> GetWishlist(Guid userId, CancellationToken cancellationToken)
    {
        await EnsureUserExists(userId, cancellationToken);

        return await repository.GetWishlist(userId, cancellationToken);
    }

    private async Task EnsureUserExists(Guid userId, CancellationToken cancellationToken)
    {
        if (!await repository.UserExists(userId, cancellationToken))
            throw new NotFoundException(nameof(User), userId);
    }
}