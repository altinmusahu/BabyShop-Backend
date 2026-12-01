using BabyShop.Domain.Dto;
using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Http;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class AuthTokenService : IAuthTokenService
{
    public void ClearAccessToken(HttpResponse response)
    {
        response.Cookies.Delete(
            "access_token",
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            });
    }

    public void SetAccessToken(HttpResponse response, LoginResponseDto tokenResponse)
    {
        response.Cookies.Append(
            "access_token",
            tokenResponse.AccessToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/",
                Expires = tokenResponse.ExpiresAt
            });
    }
}
