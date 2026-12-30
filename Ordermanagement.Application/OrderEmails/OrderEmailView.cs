using System.Globalization;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Settings;

namespace BabyShop.Application.OrderEmails;

/// <summary>
/// Everything the e-mails and the invoice print, already formatted in the order's language
/// </summary>
public sealed class OrderEmailView
{
    private const char NoBreakSpace = '\u00a0';

    private static readonly TimeZoneInfo SwissTime = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");

    private static readonly NumberFormatInfo SwissNumbers = new()
    {
        NumberGroupSeparator = "'",
        NumberDecimalSeparator = ".",
        NumberDecimalDigits = 2
    };

    private static readonly Dictionary<string, string> Brands = new()
    {
        ["twint"] = "TWINT",
        ["visa"] = "Visa",
        ["mastercard"] = "Mastercard",
        ["american-express"] = "American Express",
        ["apple-pay"] = "Apple Pay",
        ["google-pay"] = "Google Pay",
        ["samsung-pay"] = "Samsung Pay",
        ["post-finance-pay"] = "PostFinance Pay"
    };

    public required OrderEmailTexts Texts { get; init; }
    public required string Language { get; init; }
    public required bool IsTest { get; init; }
    public required string Number { get; init; }
    public required string FirstName { get; init; }
    public required DateTimeOffset IssuedAt { get; init; }
    public required string Date { get; init; }

    /// <summary>
    /// "TWINT", "Visa"…, empty if unknown
    /// </summary>
    public required string PaidWith { get; init; }

    public required string CompanyUid { get; init; }
    public required IReadOnlyList<string> Billing { get; init; }
    public required IReadOnlyList<string> Delivery { get; init; }
    public required string ShippingMethod { get; init; }
    public required bool ShowsVat { get; init; }
    public required IReadOnlyList<Item> Items { get; init; }
    public required IReadOnlyList<Row> Totals { get; init; }
    public required string TotalLabel { get; init; }
    public required string Total { get; init; }
    public required IReadOnlyList<Row> Vat { get; init; }

    public sealed record Item(string Name, string Variant, string Quantity, string UnitPrice, string Vat, string Total);

    public sealed record Row(string Label, string Value);

    public static OrderEmailView Create(Order order, Payment payment, VatStatus vatStatus)
    {
        var language = OrderEmailTexts.LanguageFor(order.Language);
        var texts = OrderEmailTexts.For(language);
        var billing = order.BillingAddress ?? order.ShippingAddress;
        var paidAt = payment.CapturedAt ?? order.PlacedAt ?? order.CreatedAt;
        var showsVat = vatStatus != VatStatus.NotRegistered;

        return new OrderEmailView
        {
            Texts = texts,
            Language = language,
            IsTest = payment.IsTest,
            Number = $"BB-{order.OrderNumber}",
            FirstName = billing.FirstName,
            IssuedAt = paidAt,
            Date = TimeZoneInfo.ConvertTime(paidAt, SwissTime).ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
            PaidWith = payment.CardBrand is not null ? Brands.GetValueOrDefault(payment.CardBrand, string.Empty) : string.Empty,
            CompanyUid = $"{texts.Uid} {Company.UidFor(language, vatStatus)}",
            Billing = AddressLines(billing, texts),
            Delivery = AddressLines(order.ShippingAddress, texts),
            ShippingMethod = order.ShippingMethodName ?? string.Empty,
            ShowsVat = showsVat,
            Items = order.Items
                .Select(item => new Item(item.ProductName, item.VariantName ?? string.Empty, item.Quantity.ToString(CultureInfo.InvariantCulture),
                    Chf(item.UnitPrice), showsVat ? $"{Rate(item.VatRate)} %" : string.Empty, Chf(item.LineTotal)))
                .ToList(),
            Totals = TotalRows(order, texts),
            TotalLabel = showsVat ? texts.Total : TotalWithoutVat(language),
            // What the customer paid now: a gift card is one of the lines above it
            Total = Chf(order.AmountDue),
            Vat = showsVat ? VatRows(order, texts) : []
        };
    }

    /// <summary>
    /// "CHF 1'249.00", as everywhere in the shop
    /// </summary>
    public static string Chf(decimal amount)
        => $"{(amount < 0 ? "−" : string.Empty)}CHF{NoBreakSpace}{Math.Abs(amount).ToString("N2", SwissNumbers)}";

    private static string Rate(decimal rate) => rate.ToString("0.##", CultureInfo.InvariantCulture);

    private static string TotalWithoutVat(string language) => language == "it" ? "Totale" : "Total";

    private static List<Row> TotalRows(Order order, OrderEmailTexts texts)
    {
        var rows = new List<Row> { new(texts.Subtotal, Chf(order.Subtotal)) };

        if (order.DiscountTotal > 0)
            rows.Add(new Row(texts.Discount, Chf(-order.DiscountTotal)));

        rows.Add(new Row(texts.Shipping, order.ShippingTotal == 0 ? texts.Free : Chf(order.ShippingTotal)));

        if (order.VoucherTotal > 0)
            rows.Add(new Row(texts.Voucher, Chf(-order.VoucherTotal)));

        return rows;
    }

    /// <summary>
    /// VAT per rate, or only the total when the lines do not add up to it (VAT on delivery, say)
    /// </summary>
    private static List<Row> VatRows(Order order, OrderEmailTexts texts)
    {
        var byRate = order.Items
            .Where(item => item.VatRate > 0)
            .GroupBy(item => item.VatRate)
            .OrderBy(group => group.Key)
            .Select(group => (Rate: group.Key, Amount: group.Sum(item => item.TaxAmount)))
            .ToList();

        if (byRate.Count > 0 && byRate.Sum(vat => vat.Amount) == order.TaxTotal)
            return byRate.Select(vat => new Row(OrderEmailTexts.Fill(texts.VatOf, ("rate", Rate(vat.Rate))), Chf(vat.Amount))).ToList();

        return order.TaxTotal > 0 ? [new Row(texts.VatTotal, Chf(order.TaxTotal))] : [];
    }

    private static List<string> AddressLines(OrderAddress address, OrderEmailTexts texts)
        => new[]
            {
                address.Company,
                $"{address.FirstName} {address.LastName}",
                $"{address.Street} {address.HouseNumber}",
                address.AddressLine2,
                $"{address.PostalCode} {address.City}",
                texts.Country.GetValueOrDefault(address.CountryCode, address.CountryCode)
            }
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => line!.Trim())
            .ToList();
}
