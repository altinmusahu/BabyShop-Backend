namespace BabyShop.Domain.Utils.Services;

/// <summary>
/// Payrexx API. Every method throws PaymentProviderException when Payrexx is unreachable or refuses the request
/// </summary>
public interface IPayrexxClient
{
    /// <summary>
    /// Whether the settings of the Payrexx account are filled in
    /// </summary>
    bool IsConfigured { get; }

    /// <summary>
    /// Creates a Gateway (a payment page). Methods the account does not have are left out; with none left, the page offers every
    /// method of the account
    /// </summary>
    Task<PayrexxGateway> CreateGateway(CreatePayrexxGateway request, CancellationToken cancellationToken);

    /// <summary>
    /// Asks how a Gateway stands. Returns null if it does not exist (any more)
    /// </summary>
    /// <param name="allowCached">Accept an answer that is a few seconds old</param>
    Task<PayrexxGateway?> GetGateway(long gatewayId, bool allowCached, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a Gateway, so that it cannot be paid any more
    /// </summary>
    Task DeleteGateway(long gatewayId, CancellationToken cancellationToken);
}

/// <summary>
/// A payment page to create
/// </summary>
/// <param name="Amount">In cents</param>
/// <param name="Methods">Payrexx ids of the methods to offer, null for all</param>
/// <param name="Fields">Prefills the customer's details</param>
public record CreatePayrexxGateway(int Amount, string Currency, string ReferenceId, string Purpose, string Language, int ValidityMinutes,
    string SuccessUrl, string FailedUrl, string CancelUrl, IReadOnlyList<string>? Methods, IReadOnlyDictionary<string, string> Fields);

/// <summary>
/// A payment page and how its payment stands
/// </summary>
/// <param name="Amount">In cents</param>
/// <param name="Brand">How it was paid ("twint", "visa"…)</param>
/// <param name="IsTest">Paid in Payrexx's test mode</param>
public record PayrexxGateway(long Id, string Status, string? Link, string? ReferenceId, long? Amount, string? Currency, string? Brand, bool IsTest,
    DateTimeOffset? PaidAt);
