using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

/// <summary>
/// Online payment of an Order on a Payrexx page
/// </summary>
public interface IPaymentSessionService
{
    /// <summary>
    /// Creates a payment page for what remains to be paid and stores it as a pending Payment
    /// </summary>
    Task<PaymentSessionResponseDto> StartSession(Guid orderId, StartPaymentSessionRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Says whether the Order is paid. Asks Payrexx while it is not settled, and records the answer
    /// </summary>
    Task<PaymentSessionStatusResponseDto> GetStatus(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Payrexx says something changed: asks it about every payment of the Order and records the answers. Does nothing for an unknown Order
    /// </summary>
    Task HandleNotification(Guid orderId, CancellationToken cancellationToken);
}
