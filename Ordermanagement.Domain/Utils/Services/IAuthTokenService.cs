using System.Net;
using static BabyShop.Domain.Dto.RecordResponseDto;
using Microsoft.AspNetCore.Http;

namespace BabyShop.Domain.Utils.Services;

public interface IAuthTokenService
{
    void SetAccessToken(HttpResponse response, LoginResponseDto tokenResponse);

    void ClearAccessToken(HttpResponse response);
}