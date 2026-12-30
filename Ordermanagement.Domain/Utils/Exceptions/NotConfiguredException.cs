namespace BabyShop.Domain.Utils.Exceptions;

/// <summary>
/// Thrown when a feature is switched off because its settings are missing. Returned as 503
/// </summary>
public class NotConfiguredException(string message) : Exception(message);
