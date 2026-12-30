namespace BabyShop.Domain.Utils.Exceptions;

/// <summary>
/// Thrown when the payment provider is unreachable or refuses a request. Returned as 502; the message is only logged
/// </summary>
public class PaymentProviderException(string message, Exception? innerException = null) : Exception(message, innerException);
