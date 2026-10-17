using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Services;

public interface IVoucherService
{
    /// <summary>
    /// Issues a Voucher by hand with a new code
    /// </summary>
    Task<VoucherResponseDto> IssueVoucher(IssueVoucherRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a Voucher by code
    /// </summary>
    Task<VoucherResponseDto> GetVoucherByCode(string code, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the Vouchers of a User
    /// </summary>
    Task<List<VoucherResponseDto>> GetVouchersForUser(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the Transactions of a Voucher
    /// </summary>
    Task<List<VoucherTransactionResponseDto>> GetTransactions(string code, CancellationToken cancellationToken);

    /// <summary>
    /// Pays part of an Order with a Voucher
    /// </summary>
    Task<VoucherResponseDto> RedeemVoucher(string code, RedeemVoucherRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a Voucher Campaign
    /// </summary>
    Task<CreatedResponseDto> CreateCampaign(CreateVoucherCampaignRequestDto requestDto, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all Voucher Campaigns
    /// </summary>
    Task<List<VoucherCampaignResponseDto>> GetCampaigns(CancellationToken cancellationToken);

    /// <summary>
    /// Gives a User a personal Voucher from a Campaign
    /// </summary>
    Task<VoucherResponseDto> ClaimCampaign(ClaimVoucherCampaignRequestDto requestDto, CancellationToken cancellationToken);
}
