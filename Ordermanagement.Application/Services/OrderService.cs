using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Pagination;
using BabyShop.Domain.Utils.Exceptions;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Application.Services;

public class OrderService(IOrderRepository repository, IStockRepository stockRepository) : IOrderService
{
    private const string Currency = "CHF";
    private const int MaxPageSize = 100;

    ///<inheritdoc />
    public async Task<OrderResponseDto> PlaceOrder(PlaceOrderRequestDto requestDto, CancellationToken cancellationToken)
    {
        var cart = await repository.GetCartForCheckout(requestDto.CartId, cancellationToken)
            ?? throw new NotFoundException(nameof(Cart), requestDto.CartId);

        if (cart.Items.Count == 0)
            throw new BusinessRuleException("The cart is empty.");

        var shippingMethod = await repository.GetShippingMethod(requestDto.ShippingMethodId, cancellationToken)
            ?? throw new NotFoundException(nameof(ShippingMethod), requestDto.ShippingMethodId);

        if (!shippingMethod.IsActive)
            throw new BusinessRuleException("This shipping method is not available.");

        foreach (var item in cart.Items)
        {
            var available = item.ProductVariant.StockItems.Sum(s => s.Available);

            if (!item.ProductVariant.IsActive || available < item.Quantity)
                throw new BusinessRuleException($"Only {Math.Max(available, 0)} left of '{ProductName(item.ProductVariant.Product, requestDto.Language)}'.");
        }

        var shippingMethodName = shippingMethod.Translations.FirstOrDefault(t => t.Language == requestDto.Language)?.Name
            ?? shippingMethod.Translations.FirstOrDefault()?.Name
            ?? shippingMethod.Code;

        // Billing defaults to the shipping address; each needs its own instance
        var order = Order.Create(cart.UserId, requestDto.Email.Trim(), requestDto.Language, Currency, shippingMethod.Id, shippingMethodName,
            ToOrderAddress(requestDto.ShippingAddress), ToOrderAddress(requestDto.BillingAddress ?? requestDto.ShippingAddress), null,
            requestDto.IsGift, requestDto.GiftMessage, requestDto.CustomerNote);

        repository.AddOrder(order);

        decimal subtotal = 0, taxTotal = 0;

        foreach (var item in cart.Items)
        {
            var variant = item.ProductVariant;
            var product = variant.Product;

            var lineTotal = variant.Price * item.Quantity;

            // Prices include VAT, so the tax is the VAT part of the line total
            var taxAmount = Math.Round(lineTotal * product.VatRate / (100 + product.VatRate), 2);

            order.AddItem(variant.Id, ProductName(product, requestDto.Language), VariantName(variant), variant.Barcode, ImageUrl(product, variant.Id),
                variant.Price, item.Quantity, 0, product.VatRate, taxAmount, lineTotal, item.GiftListItemId);

            subtotal += lineTotal;
            taxTotal += taxAmount;

            item.GiftListItem?.RegisterPurchase(item.Quantity);

            await stockRepository.AdjustStock(variant.Id, -item.Quantity, StockMovementType.Sale, order.Id, null, null, null, cart.UserId,
                cancellationToken);
        }

        var shippingTotal = shippingMethod.PriceFor(subtotal);

        order.SetTotals(subtotal, 0, shippingTotal, taxTotal, subtotal + shippingTotal, 0);
        order.ChangeStatus(OrderStatus.Placed, null, cart.UserId);

        repository.RemoveCart(cart);

        // Order, items, stock and cart removal are saved in one transaction
        await repository.SaveChanges(cancellationToken);

        return await GetOrderById(order.Id, cancellationToken);
    }

    ///<inheritdoc />
    public async Task<OrderResponseDto> GetOrderById(Guid orderId, CancellationToken cancellationToken)
        => await repository.GetOrderById(orderId, cancellationToken) ?? throw new NotFoundException(nameof(Order), orderId);

    ///<inheritdoc />
    public async Task<PagedResponse<OrderListItemResponseDto>> GetOrders(Guid? userId, OrderStatus? status, DateTime? startTime, DateTime? endTime, int page, int pageSize,
        Guid? supplierId, CancellationToken cancellationToken)
    {
        return await repository.GetOrders(userId, status, startTime, endTime, Math.Max(page, 1), Math.Clamp(pageSize, 1, MaxPageSize), supplierId, cancellationToken);
    }

    ///<inheritdoc />
    public async Task ChangeStatus(Guid orderId, ChangeOrderStatusRequestDto requestDto, CancellationToken cancellationToken)
    {
        var order = await repository.GetOrderWithItems(orderId, cancellationToken) ?? throw new NotFoundException(nameof(Order), orderId);

        var wasCancelled = order.Status == OrderStatus.Cancelled;

        order.ChangeStatus(requestDto.Status, requestDto.Note, requestDto.ChangedByUserId);

        if (requestDto.Status == OrderStatus.Cancelled && !wasCancelled)
        {
            foreach (var item in order.Items.Where(i => i.ProductVariantId is not null))
                await stockRepository.AdjustStock(item.ProductVariantId!.Value, item.Quantity, StockMovementType.Adjustment, order.Id, null, null,
                    "Order cancelled", requestDto.ChangedByUserId, cancellationToken);
        }

        await repository.SaveChanges(cancellationToken);
    }

    ///<inheritdoc />
    public async Task<List<OrderStatusHistoryResponseDto>> GetStatusHistory(Guid orderId, CancellationToken cancellationToken)
    {
        _ = await repository.GetOrderById(orderId, cancellationToken) ?? throw new NotFoundException(nameof(Order), orderId);

        return await repository.GetStatusHistory(orderId, cancellationToken);
    }

    ///<inheritdoc />
    public async Task<decimal?> GetGrandTotalByDay(DateTime day, Guid? supplierId, CancellationToken cancellationToken)
    {
        var total = await repository.GetGrandTotalByDay(day, supplierId, cancellationToken);

        if(total == 0)
        {
            return null;
        } else
        {
            return total;
        }
    }

    ///<inheritdoc />
    public async Task<int> GetNumberOfOrders(Guid? supplierId, CancellationToken cancellationToken)
    {
        return await repository.GetNumberOfOrders(supplierId, cancellationToken);
    }

    private static string ProductName(Product product, string language)
        => product.ProductTranslations.FirstOrDefault(t => t.Language == language)?.Name
            ?? product.ProductTranslations.FirstOrDefault()?.Name
            ?? product.Id.ToString();

    private static string? VariantName(ProductVariant variant)
    {
        var parts = new[] { variant.Size, variant.Color }.Where(p => !string.IsNullOrWhiteSpace(p)).ToList();
        return parts.Count == 0 ? null : string.Join(" / ", parts);
    }

    private static string? ImageUrl(Product product, Guid productVariantId)
        => product.ProductImages
            .OrderByDescending(i => i.ProductVariantId == productVariantId)
            .ThenByDescending(i => i.IsPrimary)
            .Select(i => i.FileUrl)
            .FirstOrDefault();

    private static OrderAddress ToOrderAddress(OrderAddressDto address)
        => OrderAddress.Create(address.FirstName, address.LastName, address.Company, address.Street, address.HouseNumber, address.AddressLine2,
            address.PostalCode, address.City, address.Canton, address.CountryCode, address.PhoneNumber);

    ///<inheritdoc />
    public Task<bool> HasSupplierItems(Guid orderId, Guid supplierId, CancellationToken cancellationToken)
        => repository.HasSupplierItems(orderId, supplierId, cancellationToken);
}
