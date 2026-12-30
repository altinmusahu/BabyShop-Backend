using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class PaymentRepository(BabyShopDbContext context) : IPaymentRepository
{
    private const int MaxChangeAttempts = 3;

    ///<inheritdoc />
    public Task<Order?> GetOrder(Guid orderId, CancellationToken cancellationToken)
        => context.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

    ///<inheritdoc />
    public async Task CreatePayment(Payment payment, CancellationToken cancellationToken)
    {
        await context.Payments.AddAsync(payment, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<Payment?> GetPaymentWithOrder(Guid paymentId, CancellationToken cancellationToken)
        => context.Payments
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.Id == paymentId, cancellationToken);

    ///<inheritdoc />
    public Task<PaymentResponseDto?> GetPaymentById(Guid paymentId, CancellationToken cancellationToken)
        => Project(context.Payments.AsNoTracking().Where(p => p.Id == paymentId)).FirstOrDefaultAsync(cancellationToken);

    ///<inheritdoc />
    public Task<List<PaymentResponseDto>> GetPaymentsForOrder(Guid orderId, CancellationToken cancellationToken)
        => Project(context.Payments.AsNoTracking().Where(p => p.OrderId == orderId).OrderBy(p => p.CreatedAt)).ToListAsync(cancellationToken);

    ///<inheritdoc />
    public void AddRefund(Refund refund) => context.Refunds.Add(refund);

    ///<inheritdoc />
    public Task<bool> ReturnBelongsToOrder(Guid returnRequestId, Guid orderId, CancellationToken cancellationToken)
        => context.ReturnRequests.AnyAsync(r => r.Id == returnRequestId && r.OrderId == orderId, cancellationToken);

    ///<inheritdoc />
    public Task<List<RefundResponseDto>> GetRefunds(Guid paymentId, CancellationToken cancellationToken)
        => context.Refunds
            .AsNoTracking()
            .Where(r => r.PaymentId == paymentId)
            .OrderBy(r => r.CreatedAt)
            .Select(r => new RefundResponseDto(r.Id, r.PaymentId, r.ReturnRequestId, r.Amount, r.Reason, r.Status, r.ProviderRefundId, r.ProcessedAt,
                r.CreatedAt))
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task<bool> WebhookEventExists(PaymentProvider provider, string eventId, CancellationToken cancellationToken)
        => context.PaymentWebhookEvents.AnyAsync(e => e.Provider == provider && e.EventId == eventId, cancellationToken);

    ///<inheritdoc />
    public async Task CreateWebhookEvent(PaymentWebhookEvent webhookEvent, CancellationToken cancellationToken)
    {
        await context.PaymentWebhookEvents.AddAsync(webhookEvent, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<Order?> GetOrderWithPayments(Guid orderId, CancellationToken cancellationToken)
        => context.Orders
            .AsNoTracking()
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

    ///<inheritdoc />
    public async Task<T> ChangeOrder<T>(Guid orderId, Func<Order, Task<T>> change, CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            // Nothing read before the lock may be used after it
            context.ChangeTracker.Clear();

            await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            await context.Database.ExecuteSqlAsync($"SELECT 1 FROM \"Orders\" WHERE \"Id\" = {orderId} FOR UPDATE", cancellationToken);

            var order = await context.Orders
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken) ?? throw new NotFoundException(nameof(Order), orderId);

            var result = await change(order);

            try
            {
                await context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return result;
            }
            catch (DbUpdateConcurrencyException) when (attempt < MaxChangeAttempts)
            {
                // Staff changed the Payment at the same moment (see Payment.RowVersion): decide again with the new values
            }
        }
    }

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);

    private static IQueryable<PaymentResponseDto> Project(IQueryable<Payment> query)
        => query.Select(p => new PaymentResponseDto(p.Id, p.OrderId, p.Provider, p.Method, p.Status, p.Amount, p.RefundedAmount, p.Currency,
            p.ProviderPaymentId, p.ProviderStatus, p.FailureCode, p.FailureMessage, p.CardBrand, p.CardLast4, p.AuthorizedAt, p.CapturedAt,
            p.CreatedAt));
}
