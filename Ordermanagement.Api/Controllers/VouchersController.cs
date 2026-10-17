using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/vouchers")]
public class VouchersController(IVoucherService voucherService) : ControllerBase
{
    /// <summary>
    /// Issues a Voucher by hand
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<VoucherResponseDto>> IssueVoucher(IssueVoucherRequestDto requestDto, CancellationToken cancellationToken)
    {
        var voucher = await voucherService.IssueVoucher(requestDto, cancellationToken);
        return CreatedAtAction(nameof(GetVoucherByCode), new { code = voucher.Code }, voucher);
    }

    [HttpGet("{code}")]
    public async Task<ActionResult<VoucherResponseDto>> GetVoucherByCode(string code, CancellationToken cancellationToken)
        => await voucherService.GetVoucherByCode(code, cancellationToken);

    [HttpGet]
    public async Task<ActionResult<List<VoucherResponseDto>>> GetVouchersForUser([FromQuery] Guid userId, CancellationToken cancellationToken)
        => await voucherService.GetVouchersForUser(userId, cancellationToken);

    [HttpGet("{code}/transactions")]
    public async Task<ActionResult<List<VoucherTransactionResponseDto>>> GetTransactions(string code, CancellationToken cancellationToken)
        => await voucherService.GetTransactions(code, cancellationToken);

    /// <summary>
    /// Pays part of an Order with the Voucher
    /// </summary>
    [HttpPost("{code}/redeem")]
    public async Task<ActionResult<VoucherResponseDto>> RedeemVoucher(string code, RedeemVoucherRequestDto requestDto, CancellationToken cancellationToken)
        => await voucherService.RedeemVoucher(code, requestDto, cancellationToken);

    [HttpPost("campaigns")]
    public async Task<ActionResult<CreatedResponseDto>> CreateCampaign(CreateVoucherCampaignRequestDto requestDto, CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await voucherService.CreateCampaign(requestDto, cancellationToken));

    [HttpGet("campaigns")]
    public async Task<ActionResult<List<VoucherCampaignResponseDto>>> GetCampaigns(CancellationToken cancellationToken)
        => await voucherService.GetCampaigns(cancellationToken);

    /// <summary>
    /// Gives the User a personal Voucher from a Campaign claim code
    /// </summary>
    [HttpPost("campaigns/claim")]
    public async Task<ActionResult<VoucherResponseDto>> ClaimCampaign(ClaimVoucherCampaignRequestDto requestDto, CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await voucherService.ClaimCampaign(requestDto, cancellationToken));
}
