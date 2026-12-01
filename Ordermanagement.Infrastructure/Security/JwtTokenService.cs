using System.Text;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils;
using BabyShop.Domain.Utils.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Security;

public class JwtTokenService(IOptions<JwtSettings> options) : ITokenService
{
    ///<inheritdoc />
    public LoginResponseDto CreateToken(User user)
    {
        var settings = options.Value;
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(settings.ExpiryMinutes);

        var claims = new Dictionary<string, object>
        {
            [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),
            [JwtRegisteredClaimNames.Email] = user.Email,
            [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString(),
            ["role"] = user.Role.ToString()
        };

        // A supplier's account is limited to its supplier's data (see AppClaims.SupplierId)
        if (user.SupplierId is not null)
            claims[AppClaims.SupplierId] = user.SupplierId.Value.ToString();

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            Expires = expiresAt.UtcDateTime,
            Claims = claims,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)), SecurityAlgorithms.HmacSha256)
        };

        return new LoginResponseDto(new JsonWebTokenHandler().CreateToken(descriptor), expiresAt, user.Id, user.Role, user.SupplierId);
    }
}
