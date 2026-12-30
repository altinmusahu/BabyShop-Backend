namespace BabyShop.Domain.Utils.Exceptions;

/// <summary>
/// Thrown when the state of a record does not allow the request (e.g. paying a cancelled order). Returned as 409
/// </summary>
public class ConflictException(string message) : Exception(message);
