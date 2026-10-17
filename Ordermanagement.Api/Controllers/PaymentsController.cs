using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController(IPaymentService paymentService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreatedResponseDto>> CreatePayment(CreatePaymentRequestDto requestDto, CancellationToken cancellationToken)
    {
        var created = await paymentService.CreatePayment(requestDto, cancellationToken);
        return CreatedAtAction(nameof(GetPaymentById), new { id = created.Id }, created);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PaymentResponseDto>> GetPaymentById(Guid id, CancellationToken cancellationToken)
        => await paymentService.GetPaymentById(id, cancellationToken);

    [HttpGet]
    public async Task<ActionResult<List<PaymentResponseDto>>> GetPaymentsForOrder([FromQuery] Guid orderId, CancellationToken cancellationToken)
        => await paymentService.GetPaymentsForOrder(orderId, cancellationToken);

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdatePaymentStatusRequestDto requestDto, CancellationToken cancellationToken)
    {
        await paymentService.UpdateStatus(id, requestDto, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/refunds")]
    public async Task<ActionResult<CreatedResponseDto>> CreateRefund(Guid id, CreateRefundRequestDto requestDto, CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await paymentService.CreateRefund(id, requestDto, cancellationToken));

    [HttpGet("{id:guid}/refunds")]
    public async Task<ActionResult<List<RefundResponseDto>>> GetRefunds(Guid id, CancellationToken cancellationToken)
        => await paymentService.GetRefunds(id, cancellationToken);

    /// <summary>
    /// Receives a webhook from a payment provider. Always answers 200 so the provider stops retrying duplicates
    /// </summary>
    [HttpPost("webhooks/{provider}")]
    public async Task<IActionResult> ReceiveWebhook(PaymentProvider provider, RecordPaymentWebhookRequestDto requestDto, CancellationToken cancellationToken)
    {
        await paymentService.RecordWebhook(provider, requestDto, cancellationToken);
        return Ok();
    }
}
