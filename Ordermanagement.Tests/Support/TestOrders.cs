using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;

namespace BabyShop.Tests.Support;

public static class TestOrders
{
    public static OrderAddress Address(string firstName = "Zoé", string lastName = "Jovanović", string? company = null)
        => OrderAddress.Create(firstName, lastName, company, "Rue de l’Église", "12b", null, "1870", "Monthey", "VS", "CH", "+41 79 000 00 00");

    /// <summary>
    /// 46.90: two items and the delivery
    /// </summary>
    public static Order Create(Guid? userId = null, string language = "fr", OrderAddress? billing = null, OrderAddress? shipping = null,
        string? shippingMethod = "PostPac Priority")
    {
        var order = Order.Create(userId, $"{Guid.NewGuid():N}@example.com", language, "CHF", null, shippingMethod, shipping ?? Address(),
            billing ?? Address(), null, false, null, null);

        order.AddItem(null, "Body", "62 / Bleu", "sku-1", null, 14.90m, 2, 0, 8.1m, 2.23m, 29.80m, null);
        order.AddItem(null, "Purée", null, "sku-2", null, 8.10m, 1, 0, 2.6m, 0.21m, 8.10m, null);
        order.SetTotals(37.90m, 0, 9.00m, 2.44m, 46.90m, 0);
        order.ChangeStatus(OrderStatus.Placed, null, userId);

        return order;
    }
}
