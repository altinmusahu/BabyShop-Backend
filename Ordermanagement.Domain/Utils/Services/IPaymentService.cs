using BabyShop.Domain.Enums;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IPaymentService
{
    /// <summary>
    /// Creates a pending Payment for an Order
    /// </summary>
    Task<CreatedResponseDto> CreatePayment(CreatePaymentRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a Payment by id
    /// </summary>
    Task<PaymentResponseDto> GetPaymentById(Guid paymentId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the Payments of an Order
    /// </summary>
    Task<List<PaymentResponseDto>> GetPaymentsForOrder(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Updates the status of a Payment and the payment status of its Order
    /// </summary>
    Task UpdateStatus(Guid paymentId, UpdatePaymentStatusRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Refunds part or all of a captured Payment
    /// </summary>
    Task<CreatedResponseDto> CreateRefund(Guid paymentId, CreateRefundRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the Refunds of a Payment
    /// </summary>
    Task<List<RefundResponseDto>> GetRefunds(Guid paymentId, CancellationToken cancellationToken);

    /// <summary>
    /// Stores a provider webhook once. Returns false if the event was already received
    /// </summary>
    Task<bool> RecordWebhook(PaymentProvider provider, RecordPaymentWebhookRequestDto requestDto, CancellationToken cancellationToken);
}
