using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class PaymentService(IPaymentRepository repository) : IPaymentService
{
    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreatePayment(CreatePaymentRequestDto requestDto, CancellationToken cancellationToken)
    {
        var order = await repository.GetOrder(requestDto.OrderId, cancellationToken) ?? throw new NotFoundException(nameof(Order), requestDto.OrderId);

        if (order.Status == OrderStatus.Cancelled)
            throw new BusinessRuleException("A cancelled order cannot be paid.");

        if (requestDto.Currency != order.Currency)
            throw new BusinessRuleException($"The order is in {order.Currency}.");

        if (requestDto.Amount <= 0 || requestDto.Amount > order.AmountDue)
            throw new BusinessRuleException($"Amount must be between 0 and the amount due of {order.AmountDue}.");

        var payment = Payment.Create(order.Id, requestDto.Provider, requestDto.Method, requestDto.Amount, requestDto.Currency,
            requestDto.ProviderPaymentId);

        await repository.CreatePayment(payment, cancellationToken);

        return new CreatedResponseDto(payment.Id);
    }

    ///<inheritdoc />
    public async Task<PaymentResponseDto> GetPaymentById(Guid paymentId, CancellationToken cancellationToken)
        => await repository.GetPaymentById(paymentId, cancellationToken) ?? throw new NotFoundException(nameof(Payment), paymentId);

    ///<inheritdoc />
    public Task<List<PaymentResponseDto>> GetPaymentsForOrder(Guid orderId, CancellationToken cancellationToken)
        => repository.GetPaymentsForOrder(orderId, cancellationToken);

    ///<inheritdoc />
    public async Task UpdateStatus(Guid paymentId, UpdatePaymentStatusRequestDto requestDto, CancellationToken cancellationToken)
    {
        var payment = await repository.GetPaymentWithOrder(paymentId, cancellationToken) ?? throw new NotFoundException(nameof(Payment), paymentId);

        payment.UpdateStatus(requestDto.Status, requestDto.ProviderStatus, requestDto.FailureCode, requestDto.FailureMessage, requestDto.CardBrand,
            requestDto.CardLast4);

        OrderPaymentStatus? orderPaymentStatus = requestDto.Status switch
        {
            PaymentStatus.Authorized => OrderPaymentStatus.Authorized,
            PaymentStatus.Captured => OrderPaymentStatus.Paid,
            PaymentStatus.Failed => OrderPaymentStatus.Failed,
            PaymentStatus.PartiallyRefunded => OrderPaymentStatus.PartiallyRefunded,
            PaymentStatus.Refunded => OrderPaymentStatus.Refunded,
            _ => null
        };

        // A failed retry must not hide an earlier successful payment
        if (orderPaymentStatus is not null && !(orderPaymentStatus == OrderPaymentStatus.Failed && payment.Order.PaymentStatus == OrderPaymentStatus.Paid))
            payment.Order.SetPaymentStatus(orderPaymentStatus.Value);

        await repository.SaveChanges(cancellationToken);
    }

    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreateRefund(Guid paymentId, CreateRefundRequestDto requestDto, CancellationToken cancellationToken)
    {
        var payment = await repository.GetPaymentWithOrder(paymentId, cancellationToken) ?? throw new NotFoundException(nameof(Payment), paymentId);

        if (requestDto.ReturnRequestId is not null
            && !await repository.ReturnBelongsToOrder(requestDto.ReturnRequestId.Value, payment.OrderId, cancellationToken))
            throw new BusinessRuleException("The return does not belong to the order of this payment.");

        payment.AddRefund(requestDto.Amount);

        payment.Order.SetPaymentStatus(payment.Status == PaymentStatus.Refunded
            ? OrderPaymentStatus.Refunded
            : OrderPaymentStatus.PartiallyRefunded);

        var refund = Refund.Create(payment.Id, requestDto.ReturnRequestId, requestDto.Amount, requestDto.Reason, requestDto.CreatedByUserId);

        repository.AddRefund(refund);

        await repository.SaveChanges(cancellationToken);

        return new CreatedResponseDto(refund.Id);
    }

    ///<inheritdoc />
    public Task<List<RefundResponseDto>> GetRefunds(Guid paymentId, CancellationToken cancellationToken)
        => repository.GetRefunds(paymentId, cancellationToken);

    ///<inheritdoc />
    public async Task<bool> RecordWebhook(PaymentProvider provider, RecordPaymentWebhookRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (await repository.WebhookEventExists(provider, requestDto.EventId, cancellationToken))
            return false;

        await repository.CreateWebhookEvent(PaymentWebhookEvent.Create(provider, requestDto.EventId, requestDto.EventType, requestDto.Payload),
            cancellationToken);

        return true;
    }
}
