namespace BabyShop.Domain.Utils.Exceptions;

/// <summary>
/// Thrown when a request breaks a business rule (e.g. not enough stock). Returned as 400
/// </summary>
public class BusinessRuleException(string message) : Exception(message);
