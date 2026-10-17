namespace BabyShop.Domain.Utils.Exceptions;

/// <summary>
/// Thrown when a requested record does not exist. Returned as 404
/// </summary>
public class NotFoundException(string entityName, object key)
    : Exception($"{entityName} '{key}' was not found.");
