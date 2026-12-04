using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class AuthController
{
    public static void MapAuthController(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth").AllowAnonymous();

        group.MapPost("/register", async (RegisterUserRequestDto requestDto, IUserService service, CancellationToken cancellationToken) =>
        {
            var result = await service.Register(requestDto, cancellationToken);

            return Results.Created($"/api/users/{result.Id}", result);
        });

        group.MapPost("/login", 
            async (LoginRequestDto requestDto, IUserService service, IAuthTokenService authTokenService, HttpResponse response, CancellationToken cancellationToken) =>
        {
            var result = await service.Login(requestDto, cancellationToken);

            authTokenService.SetAccessToken(response, result);

            return Results.Ok(new
            {
                result.UserId,
                result.Role
            });
        });

        // "Sign in with Google" button and One Tap: the browser sends the Google ID token, the API sets the access_token cookie
        group.MapPost("/google",
            async (GoogleLoginRequestDto requestDto, IUserService service, IAuthTokenService authTokenService, HttpResponse response, CancellationToken cancellationToken) =>
        {
            var result = await service.LoginWithGoogle(requestDto, cancellationToken);

            authTokenService.SetAccessToken(response, result);

            return Results.Ok(new
            {
                result.UserId,
                result.Role
            });
        });

        group.MapPost("/login_admin",  async (LoginRequestDto requestDto, IUserService service, IAuthTokenService authTokenService, HttpResponse response, CancellationToken cancellationToken) =>
        {
            var result = await service.LoginByAdminPanel(requestDto, cancellationToken);

            authTokenService.SetAccessToken(response, result);

            return Results.Ok(result);
        });

        group.MapPost("/signup_and_login", async (SignupAsStaffRequestDto requestDto, IUserService service, IAuthTokenService authTokenService, HttpResponse response, CancellationToken cancellationToken) =>
        {
            var result = await service.SignupAsStaff(requestDto, cancellationToken);

            authTokenService.SetAccessToken(response, result);

            return Results.Ok(result);
        });

        group.MapPost("/logout", (IAuthTokenService authTokenService, HttpResponse response) =>
        {
            authTokenService.ClearAccessToken(response);

            return Results.NoContent();
        });
    }
}
