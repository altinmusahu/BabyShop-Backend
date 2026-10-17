namespace BabyShop.Domain.Utils.Exceptions;

/// <summary>
/// Thrown when the caller is logged in but may not access this record. Returned as 403
/// </summary>
public class ForbiddenException(string message = "You do not have access to this record.") : Exception(message);
