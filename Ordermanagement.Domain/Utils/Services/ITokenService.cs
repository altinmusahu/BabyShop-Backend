using BabyShop.Domain.Entities;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface ITokenService
{
    /// <summary>
    /// Creates a signed access token (JWT) for a User
    /// </summary>
    /// <param name="user">Logged in user</param>
    /// <returns>Token with its expiry</returns>
    LoginResponseDto CreateToken(User user);
}
