using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Domain.Utils.Repositories;

public interface IVoucherRepository
{
    /// <summary>
    /// Adds a Voucher (generates its id). Does not save
    /// </summary>
    void AddVoucher(Voucher voucher);

    /// <summary>
    /// Adds a Voucher Transaction. Does not save
    /// </summary>
    void AddTransaction(VoucherTransaction transaction);

    /// <summary>
    /// Checks if a voucher code is already used
    /// </summary>
    Task<bool> CodeExists(string code, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a tracked Voucher by code for changes, or null
    /// </summary>
    Task<Voucher?> GetVoucherByCode(string code, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the Vouchers of a User
    /// </summary>
    Task<List<VoucherResponseDto>> GetVouchersForUser(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the Transactions of a Voucher, oldest first
    /// </summary>
    Task<List<VoucherTransactionResponseDto>> GetTransactions(Guid voucherId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a tracked Order for changes, or null
    /// </summary>
    Task<Order?> GetOrder(Guid orderId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a User exists
    /// </summary>
    Task<bool> UserExists(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a Voucher Campaign in database
    /// </summary>
    Task CreateCampaign(VoucherCampaign campaign, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if a claim code is already used
    /// </summary>
    Task<bool> ClaimCodeExists(string claimCode, CancellationToken cancellationToken);

    /// <summary>
    /// Returns all Voucher Campaigns, newest first
    /// </summary>
    Task<List<VoucherCampaignResponseDto>> GetCampaigns(CancellationToken cancellationToken);

    /// <summary>
    /// Returns a tracked Campaign by claim code for changes, or null
    /// </summary>
    Task<VoucherCampaign?> GetCampaignByClaimCode(string claimCode, CancellationToken cancellationToken);

    /// <summary>
    /// Counts the Vouchers a User already got from a Campaign
    /// </summary>
    Task<int> CountUserVouchersFromCampaign(Guid userId, Guid campaignId, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if the User has an approved document of this type
    /// </summary>
    Task<bool> UserHasApprovedDocument(Guid userId, UserDocumentType type, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes
    /// </summary>
    Task SaveChanges(CancellationToken cancellationToken);
}
