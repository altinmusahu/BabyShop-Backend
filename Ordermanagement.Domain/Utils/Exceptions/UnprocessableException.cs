namespace BabyShop.Domain.Utils.Exceptions;

/// <summary>
/// Thrown when a well-formed request asks for something this API does not offer. Returned as 422
/// </summary>
public class UnprocessableException(string message) : Exception(message);
