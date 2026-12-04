using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Services;
using Google.Apis.Auth;
using Microsoft.Extensions.Options;

namespace BabyShop.Infrastructure.Security;

/// <summary>
/// Validates Google ID tokens against Google's public keys (downloaded and cached by Google.Apis.Auth)
/// </summary>
public class GoogleTokenValidator(IOptions<GoogleSettings> options) : IGoogleTokenValidator
{
    ///<inheritdoc />
    public async Task<GoogleIdentity> Validate(string idToken)
    {
        var clientId = options.Value.ClientId;

        if (string.IsNullOrWhiteSpace(clientId))
            throw new InvalidOperationException("Google:ClientId is not set. Set it in appsettings or with the Google__ClientId environment variable.");

        if (string.IsNullOrWhiteSpace(idToken))
            throw new UnauthorizedException("Google sign-in failed. Please try again.");

        GoogleJsonWebSignature.Payload payload;
        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(idToken, new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = [clientId]
            });
        }
        catch (InvalidJwtException)
        {
            throw new UnauthorizedException("Google sign-in failed. Please try again.");
        }

        return new GoogleIdentity(payload.Subject, payload.Email, payload.EmailVerified, payload.GivenName, payload.FamilyName);
    }
}
