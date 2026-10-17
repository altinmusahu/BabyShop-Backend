namespace BabyShop.Domain.Utils.Exceptions;

/// <summary>
/// Thrown when the caller is not logged in or the login is wrong. Returned as 401
/// </summary>
public class UnauthorizedException(string message) : Exception(message);
