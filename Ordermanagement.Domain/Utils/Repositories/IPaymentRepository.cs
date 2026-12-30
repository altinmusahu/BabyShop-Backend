using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IPaymentRepository
{
    /// <summary>
    /// Returns an Order (read only), or null
    /// </summary>
    Task<Order?> GetOrder(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a Payment in database
    /// </summary>
    Task CreatePayment(Payment payment, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a tracked Payment with its Order for changes, or null
    /// </summary>
    Task<Payment?> GetPaymentWithOrder(Guid paymentId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a Payment by id, or null
    /// </summary>
    Task<PaymentResponseDto?> GetPaymentById(Guid paymentId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the Payments of an Order
    /// </summary>
    Task<List<PaymentResponseDto>> GetPaymentsForOrder(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a Refund (generates its id). Does not save
    /// </summary>
    void AddRefund(Refund refund);

    /// <summary>
    /// Checks that the Return Request belongs to the Order
    /// </summary>
    Task<bool> ReturnBelongsToOrder(Guid returnRequestId, Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the Refunds of a Payment
    /// </summary>
    Task<List<RefundResponseDto>> GetRefunds(Guid paymentId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a webhook event was already received
    /// </summary>
    Task<bool> WebhookEventExists(PaymentProvider provider, string eventId, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a Payment Webhook Event in database
    /// </summary>
    Task CreateWebhookEvent(PaymentWebhookEvent webhookEvent, CancellationToken cancellationToken);

    /// <summary>
    /// Returns an Order with its Payments (read only), or null
    /// </summary>
    Task<Order?> GetOrderWithPayments(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Changes an Order and its Payments while no other request can: locks the Order, loads it with its Payments, runs the change and
    /// saves everything in one transaction. The change may run again if a Payment was changed without the lock. Returns its result
    /// </summary>
    Task<T> ChangeOrder<T>(Guid orderId, Func<Order, Task<T>> change, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);
}
