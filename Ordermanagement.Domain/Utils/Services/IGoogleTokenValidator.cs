namespace BabyShop.Domain.Utils.Services;

/// <summary>
/// The person a Google ID token was issued for
/// </summary>
/// <param name="Subject">Google's stable id for the account ("sub"); the email can change, this never does</param>
/// <param name="Email">Email of the Google account</param>
/// <param name="EmailVerified">Whether Google has verified that the person owns the email</param>
/// <param name="FirstName">Given name, when the account shares it</param>
/// <param name="LastName">Family name, when the account shares it</param>
public record GoogleIdentity(string Subject, string Email, bool EmailVerified, string? FirstName, string? LastName);

public interface IGoogleTokenValidator
{
    /// <summary>
    /// Checks a Google ID token (signature, issuer, expiry and that it was issued for the shop's client id)
    /// </summary>
    /// <param name="idToken">The "credential" Google Identity Services gave the browser</param>
    /// <returns>The Google account it belongs to</returns>
    /// <exception cref="Exceptions.UnauthorizedException">The token is invalid or expired</exception>
    Task<GoogleIdentity> Validate(string idToken);
}
