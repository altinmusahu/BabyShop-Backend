using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class VoucherService(IVoucherRepository repository) : IVoucherService
{
    private const string Currency = "CHF";
    private const int CodeLength = 12;

    ///<inheritdoc />
    public async Task<VoucherResponseDto> IssueVoucher(IssueVoucherRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.Amount <= 0)
            throw new BusinessRuleException("Amount must be above 0.");

        if (requestDto.OwnerUserId is not null && !await repository.UserExists(requestDto.OwnerUserId.Value, cancellationToken))
            throw new NotFoundException(nameof(User), requestDto.OwnerUserId.Value);

        var voucher = Voucher.Create(await NewCode(cancellationToken), requestDto.OwnerUserId, null, VoucherSource.Manual, requestDto.Amount,
            requestDto.Currency, requestDto.ExpiresAt, null);

        repository.AddVoucher(voucher);
        repository.AddTransaction(VoucherTransaction.Create(voucher.Id, VoucherTransactionType.Issue, requestDto.Amount, requestDto.Amount, null,
            requestDto.Note, requestDto.CreatedByUserId));

        await repository.SaveChanges(cancellationToken);

        return ToDto(voucher);
    }

    ///<inheritdoc />
    public async Task<VoucherResponseDto> GetVoucherByCode(string code, CancellationToken cancellationToken)
        => ToDto(await FindVoucher(code, cancellationToken));

    ///<inheritdoc />
    public Task<List<VoucherResponseDto>> GetVouchersForUser(Guid userId, CancellationToken cancellationToken)
        => repository.GetVouchersForUser(userId, cancellationToken);

    ///<inheritdoc />
    public async Task<List<VoucherTransactionResponseDto>> GetTransactions(string code, CancellationToken cancellationToken)
    {
        var voucher = await FindVoucher(code, cancellationToken);

        return await repository.GetTransactions(voucher.Id, cancellationToken);
    }

    ///<inheritdoc />
    public async Task<VoucherResponseDto> RedeemVoucher(string code, RedeemVoucherRequestDto requestDto, CancellationToken cancellationToken)
    {
        var voucher = await FindVoucher(code, cancellationToken);

        var order = await repository.GetOrder(requestDto.OrderId, cancellationToken) ?? throw new NotFoundException(nameof(Order), requestDto.OrderId);

        if (order.Currency != voucher.Currency)
            throw new BusinessRuleException($"The voucher is in {voucher.Currency} but the order is in {order.Currency}.");

        var balanceAfter = voucher.Redeem(requestDto.Amount);
        order.ApplyVoucher(requestDto.Amount);

        repository.AddTransaction(VoucherTransaction.Create(voucher.Id, VoucherTransactionType.Redeem, -requestDto.Amount, balanceAfter, order.Id,
            null, null));

        // If two requests redeem the same voucher at once, the row version makes the second one fail (409)
        await repository.SaveChanges(cancellationToken);

        return ToDto(voucher);
    }

    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreateCampaign(CreateVoucherCampaignRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.VoucherAmount <= 0)
            throw new BusinessRuleException("VoucherAmount must be above 0.");

        if (requestDto.MaxPerUser <= 0)
            throw new BusinessRuleException("MaxPerUser must be above 0.");

        var claimCode = requestDto.ClaimCode?.Trim().ToUpperInvariant();

        if (claimCode is not null && await repository.ClaimCodeExists(claimCode, cancellationToken))
            throw new BusinessRuleException($"Claim code '{claimCode}' is already used.");

        var campaign = VoucherCampaign.Create(requestDto.Name, requestDto.Description, claimCode, requestDto.VoucherAmount, requestDto.MaxVouchers,
            requestDto.MaxPerUser, requestDto.RequiredDocumentType, requestDto.StartsAt, requestDto.EndsAt, requestDto.VoucherValidityDays);

        await repository.CreateCampaign(campaign, cancellationToken);

        return new CreatedResponseDto(campaign.Id);
    }

    ///<inheritdoc />
    public Task<List<VoucherCampaignResponseDto>> GetCampaigns(CancellationToken cancellationToken)
        => repository.GetCampaigns(cancellationToken);

    ///<inheritdoc />
    public async Task<VoucherResponseDto> ClaimCampaign(ClaimVoucherCampaignRequestDto requestDto, CancellationToken cancellationToken)
    {
        var claimCode = requestDto.ClaimCode.Trim().ToUpperInvariant();

        var campaign = await repository.GetCampaignByClaimCode(claimCode, cancellationToken)
            ?? throw new NotFoundException(nameof(VoucherCampaign), claimCode);

        if (!await repository.UserExists(requestDto.UserId, cancellationToken))
            throw new NotFoundException(nameof(User), requestDto.UserId);

        var now = DateTimeOffset.UtcNow;

        if (!campaign.IsRunning(now))
            throw new BusinessRuleException("This campaign is not running or has no vouchers left.");

        if (await repository.CountUserVouchersFromCampaign(requestDto.UserId, campaign.Id, cancellationToken) >= campaign.MaxPerUser)
            throw new BusinessRuleException("You already claimed this campaign.");

        if (campaign.RequiredDocumentType is not null
            && !await repository.UserHasApprovedDocument(requestDto.UserId, campaign.RequiredDocumentType.Value, cancellationToken))
            throw new BusinessRuleException($"This campaign needs an approved {campaign.RequiredDocumentType} document.");

        DateTimeOffset? expiresAt = campaign.VoucherValidityDays is not null ? now.AddDays(campaign.VoucherValidityDays.Value) : null;

        var voucher = Voucher.Create(await NewCode(cancellationToken), requestDto.UserId, campaign.Id, VoucherSource.Campaign, campaign.VoucherAmount,
            Currency, expiresAt, null);

        campaign.RegisterIssued();

        repository.AddVoucher(voucher);
        repository.AddTransaction(VoucherTransaction.Create(voucher.Id, VoucherTransactionType.Issue, voucher.InitialAmount, voucher.InitialAmount,
            null, $"Campaign {campaign.Name}", null));

        // The campaign row version stops two claims from passing MaxVouchers at the same time
        await repository.SaveChanges(cancellationToken);

        return ToDto(voucher);
    }

    private async Task<Voucher> FindVoucher(string code, CancellationToken cancellationToken)
        => await repository.GetVoucherByCode(code.Trim().ToUpperInvariant(), cancellationToken) ?? throw new NotFoundException(nameof(Voucher), code);

    private async Task<string> NewCode(CancellationToken cancellationToken)
    {
        string code;
        do
        {
            code = CodeGenerator.Generate(CodeLength);
        }
        while (await repository.CodeExists(code, cancellationToken));

        return code;
    }

    private static VoucherResponseDto ToDto(Voucher voucher)
        => new(voucher.Id, voucher.Code, voucher.OwnerUserId, voucher.CampaignId, voucher.Source, voucher.InitialAmount, voucher.Balance,
            voucher.Currency, voucher.Status, voucher.ExpiresAt, voucher.CreatedAt);
}
