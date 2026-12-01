using System.Security.Claims;
using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class UsersController
{
    public static void MapUsersController(this WebApplication app)
    {
        // Logged in users only; each endpoint checks the user is themselves or staff
        var group = app.MapGroup("/api/users").WithTags("Users");

        // Admin user list: filtered, searched, sorted and paged in the database. Pass role=Customer for customers only
        group.MapGet("/", async (ClaimsPrincipal user, IUserService service, CancellationToken cancellationToken, string? q = null,
            UserRole? role = null, UserStatus? status = null, string? sort = null, int page = 1, int pageSize = 25, Guid? supplierId = null) =>
        {
            // A supplier's account lists its own supplier's accounts only (and so no customers)
            var result = await service.GetUsers(q, role, status, sort, page, pageSize, user.ResolveSupplierScope(supplierId), cancellationToken);

            return Results.Ok(result);
        }).RequireAuthorization(Policies.Staff);

        group.MapGet("/me", async (ClaimsPrincipal user, IUserService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetUserById(user.GetRequiredUserId(), cancellationToken);

            return Results.Ok(result);

        });

        group.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal user, IUserService service, CancellationToken cancellationToken) =>
        {
            user.EnsureOwnerOrStaff(id);

            var result = await service.GetUserById(id, cancellationToken);

            return Results.Ok(result);
        });

        group.MapPut("/{id:guid}/role", async (Guid id, ChangeUserRoleRequestDto requestDto, IUserService service,
            CancellationToken cancellationToken) =>
        {
            await service.ChangeRole(id, requestDto, cancellationToken);

            return Results.NoContent();
        }).RequireAuthorization(Policies.Admin);

        group.MapPost("/create-user", async (RegisterUserRequestDto requestDto, IUserService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateUser(requestDto, cancellationToken);

            return Results.Created($"/api/users/{result.Id}", result);
        }).RequireAuthorization(Policies.Admin);

        group.MapPost("/{id:guid}/addresses", async (Guid id, CreateAddressRequestDto requestDto, ClaimsPrincipal user, IUserService service,
            CancellationToken cancellationToken) =>
        {
            user.EnsureOwnerOrStaff(id);

            var result = await service.AddAddress(id, requestDto, cancellationToken);

            return Results.Created($"/api/users/{id}/addresses", result);
        });

        group.MapGet("/{id:guid}/addresses", async (Guid id, ClaimsPrincipal user, IUserService service, CancellationToken cancellationToken) =>
        {
            user.EnsureOwnerOrStaff(id);

            var result = await service.GetAddresses(id, cancellationToken);

            return Results.Ok(result);
        });

        group.MapPost("/{id:guid}/children", async (Guid id, CreateChildProfileRequestDto requestDto, ClaimsPrincipal user, IUserService service,
            CancellationToken cancellationToken) =>
        {
            user.EnsureOwnerOrStaff(id);

            var result = await service.AddChildProfile(id, requestDto, cancellationToken);

            return Results.Created($"/api/users/{id}/children", result);
        });

        group.MapGet("/{id:guid}/children", async (Guid id, ClaimsPrincipal user, IUserService service, CancellationToken cancellationToken) =>
        {
            user.EnsureOwnerOrStaff(id);

            var result = await service.GetChildProfiles(id, cancellationToken);

            return Results.Ok(result);
        });

        group.MapPost("/{id:guid}/wishlist", async (Guid id, AddWishlistItemRequestDto requestDto, ClaimsPrincipal user, IUserService service,
            CancellationToken cancellationToken) =>
        {
            user.EnsureOwnerOrStaff(id);

            await service.AddToWishlist(id, requestDto, cancellationToken);

            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}/wishlist/{productId:guid}", async (Guid id, Guid productId, ClaimsPrincipal user, IUserService service,
            CancellationToken cancellationToken) =>
        {
            user.EnsureOwnerOrStaff(id);

            await service.RemoveFromWishlist(id, productId, cancellationToken);

            return Results.NoContent();
        });

        group.MapGet("/{id:guid}/wishlist", async (Guid id, ClaimsPrincipal user, IUserService service, CancellationToken cancellationToken) =>
        {
            user.EnsureOwnerOrStaff(id);

            var result = await service.GetWishlist(id, cancellationToken);

            return Results.Ok(result);
        });
    }
}
