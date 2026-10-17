using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Repositories;
using Microsoft.EntityFrameworkCore;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Infrastructure.Data.Repository;

public class VoucherRepository(BabyShopDbContext context) : IVoucherRepository
{
    ///<inheritdoc />
    public void AddVoucher(Voucher voucher) => context.Vouchers.Add(voucher);

    ///<inheritdoc />
    public void AddTransaction(VoucherTransaction transaction) => context.VoucherTransactions.Add(transaction);

    ///<inheritdoc />
    public Task<bool> CodeExists(string code, CancellationToken cancellationToken)
        => context.Vouchers.AnyAsync(v => v.Code == code, cancellationToken);

    ///<inheritdoc />
    public Task<Voucher?> GetVoucherByCode(string code, CancellationToken cancellationToken)
        => context.Vouchers.FirstOrDefaultAsync(v => v.Code == code, cancellationToken);

    ///<inheritdoc />
    public Task<List<VoucherResponseDto>> GetVouchersForUser(Guid userId, CancellationToken cancellationToken)
        => context.Vouchers
            .AsNoTracking()
            .Where(v => v.OwnerUserId == userId)
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => new VoucherResponseDto(v.Id, v.Code, v.OwnerUserId, v.CampaignId, v.Source, v.InitialAmount, v.Balance, v.Currency, v.Status,
                v.ExpiresAt, v.CreatedAt))
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task<List<VoucherTransactionResponseDto>> GetTransactions(Guid voucherId, CancellationToken cancellationToken)
        => context.VoucherTransactions
            .AsNoTracking()
            .Where(t => t.VoucherId == voucherId)
            .OrderBy(t => t.CreatedAt)
            .Select(t => new VoucherTransactionResponseDto(t.Id, t.Type, t.Amount, t.BalanceAfter, t.OrderId, t.Note, t.CreatedAt))
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task<Order?> GetOrder(Guid orderId, CancellationToken cancellationToken)
        => context.Orders.FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

    ///<inheritdoc />
    public Task<bool> UserExists(Guid userId, CancellationToken cancellationToken)
        => context.Users.AnyAsync(u => u.Id == userId && !u.IsDeleted, cancellationToken);

    ///<inheritdoc />
    public async Task CreateCampaign(VoucherCampaign campaign, CancellationToken cancellationToken)
    {
        await context.VoucherCampaigns.AddAsync(campaign, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    ///<inheritdoc />
    public Task<bool> ClaimCodeExists(string claimCode, CancellationToken cancellationToken)
        => context.VoucherCampaigns.AnyAsync(c => c.ClaimCode == claimCode, cancellationToken);

    ///<inheritdoc />
    public Task<List<VoucherCampaignResponseDto>> GetCampaigns(CancellationToken cancellationToken)
        => context.VoucherCampaigns
            .AsNoTracking()
            .OrderByDescending(c => c.StartsAt)
            .Select(c => new VoucherCampaignResponseDto(c.Id, c.Name, c.Description, c.ClaimCode, c.VoucherAmount, c.MaxVouchers, c.IssuedCount,
                c.MaxPerUser, c.RequiredDocumentType, c.StartsAt, c.EndsAt, c.VoucherValidityDays, c.IsActive))
            .ToListAsync(cancellationToken);

    ///<inheritdoc />
    public Task<VoucherCampaign?> GetCampaignByClaimCode(string claimCode, CancellationToken cancellationToken)
        => context.VoucherCampaigns.FirstOrDefaultAsync(c => c.ClaimCode == claimCode, cancellationToken);

    ///<inheritdoc />
    public Task<int> CountUserVouchersFromCampaign(Guid userId, Guid campaignId, CancellationToken cancellationToken)
        => context.Vouchers.CountAsync(v => v.OwnerUserId == userId && v.CampaignId == campaignId, cancellationToken);

    ///<inheritdoc />
    public Task<bool> UserHasApprovedDocument(Guid userId, UserDocumentType type, CancellationToken cancellationToken)
        => context.UserDocuments.AnyAsync(d => d.UserId == userId && d.Type == type && d.Status == UserDocumentStatus.Approved, cancellationToken);

    ///<inheritdoc />
    public Task SaveChanges(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
