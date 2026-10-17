using BabyShop.Domain.Entities;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class SupplierService(ISupplierRepository repository) : ISupplierService
{
    ///<inheritdoc />
    public async Task<CreatedResponseDto> CreateSupplier(CreateSupplierRequestDto requestDto, CancellationToken cancellationToken)
    {
        var supplier = Supplier.Create(requestDto.Name, requestDto.ContactName, requestDto.Email, requestDto.PhoneNumber, requestDto.Website,
            requestDto.VatNumber, requestDto.Street, requestDto.PostalCode, requestDto.City, requestDto.CountryCode, requestDto.Currency,
            requestDto.PaymentTermsDays, requestDto.DefaultLeadTimeDays, requestDto.Notes);

        await repository.CreateSupplier(supplier, cancellationToken);

        return new CreatedResponseDto(supplier.Id);
    }

    ///<inheritdoc />
    public Task<List<SupplierResponseDto>> GetSuppliers(CancellationToken cancellationToken)
        => repository.GetSuppliers(cancellationToken);

    ///<inheritdoc />
    public async Task<SupplierResponseDto> GetSupplierById(Guid supplierId, CancellationToken cancellationToken)
        => await repository.GetSupplierById(supplierId, cancellationToken) ?? throw new NotFoundException(nameof(Supplier), supplierId);

    ///<inheritdoc />
    public async Task<CreatedResponseDto> AddSupplierProduct(Guid supplierId, CreateSupplierProductRequestDto requestDto, CancellationToken cancellationToken)
    {
        if (requestDto.CostPrice < 0)
            throw new BusinessRuleException("CostPrice cannot be negative.");

        if (!await repository.SupplierExists(supplierId, cancellationToken))
            throw new NotFoundException(nameof(Supplier), supplierId);

        if (!await repository.VariantExists(requestDto.ProductVariantId, cancellationToken))
            throw new NotFoundException("ProductVariant", requestDto.ProductVariantId);

        if (await repository.SupplierProductExists(supplierId, requestDto.ProductVariantId, cancellationToken))
            throw new BusinessRuleException("This supplier already sells this variant.");

        var supplierProduct = SupplierProduct.Create(supplierId, requestDto.ProductVariantId, requestDto.SupplierSku, requestDto.CostPrice,
            requestDto.Currency, requestDto.MinOrderQuantity, requestDto.LeadTimeDays, requestDto.IsPreferred);

        await repository.CreateSupplierProduct(supplierProduct, cancellationToken);

        return new CreatedResponseDto(supplierProduct.Id);
    }

    ///<inheritdoc />
    public async Task<List<SupplierProductResponseDto>> GetSupplierProducts(Guid supplierId, CancellationToken cancellationToken)
    {
        if (!await repository.SupplierExists(supplierId, cancellationToken))
            throw new NotFoundException(nameof(Supplier), supplierId);

        return await repository.GetSupplierProducts(supplierId, cancellationToken);
    }
}
