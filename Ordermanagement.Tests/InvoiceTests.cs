using System.Text.RegularExpressions;
using BabyShop.Application.OrderEmails;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils.Services;
using BabyShop.Tests.Support;
using PdfSharp.Pdf.IO;

namespace BabyShop.Tests;

/// <summary>
/// Set EMAIL_PREVIEW_DIR to a folder to look at the e-mails and invoices these tests make
/// </summary>
public class InvoiceTests
{
    private static readonly string? PreviewFolder = Environment.GetEnvironmentVariable("EMAIL_PREVIEW_DIR");

    private static Payment Paid(Order order, string brand = "twint", bool test = false)
    {
        var payment = Payment.Create(order.Id, PaymentProvider.Payrexx, PaymentMethod.Twint, order.AmountDue, "CHF", "1");
        payment.Settle(PaymentStatus.Captured, "confirmed", test, brand, new DateTimeOffset(2026, 12, 29, 23, 30, 0, TimeSpan.Zero));

        return payment;
    }

    /// <summary>
    /// The order of the reference samples
    /// </summary>
    private static Order Sample(string language, int items = 3, decimal discount = 0, decimal shipping = 0)
    {
        var delivery = OrderAddress.Create("Zoé", "Jovanović", "Maternité de l’Hôpital du Valais", "Avenue du Grand-Champsec", "80", null,
            "1950", "Sion", "VS", "CH", null);

        var order = Order.Create(null, "zoe@example.com", language, "CHF", null, "La Poste – PostPac Priority", delivery, TestOrders.Address(),
            null, false, null, null);

        for (var i = 0; i < items; i++)
        {
            switch (i % 3)
            {
                case 0: order.AddItem(null, "Mivora Natur Bio-Karottenpüree", "6 × 120 g", "1", null, 14.90m, 2, 0, 2.60m, 0.76m, 29.80m, null); break;
                case 1: order.AddItem(null, "Lunavero Play – Tour à empiler en bois", "Pastel Rainbow", "2", null, 19.90m, 1, 0, 8.10m, 1.49m, 19.90m, null); break;
                default:
                    order.AddItem(null, "Gigoteuse d’hiver en coton biologique avec manches amovibles, très longue désignation", "70 cm · Bleu nuit",
                        "3", null, 89.00m, 1, 0, 8.10m, 6.67m, 89.00m, null);
                    break;
            }
        }

        var subtotal = order.Items.Sum(i => i.LineTotal);
        order.SetTotals(subtotal, discount, shipping, order.Items.Sum(i => i.TaxAmount), subtotal - discount + shipping, 0);

        return order;
    }

    private static EmailMessage Compose(string name, OrderEmailKind kind, Order order, Payment payment, VatStatus vat = VatStatus.Unconfirmed)
    {
        var message = OrderEmailComposer.Compose(kind, order, payment, new ShopSettings { VatStatus = vat });

        if (PreviewFolder is not null)
        {
            Directory.CreateDirectory(PreviewFolder);
            var html = message.Html;

            foreach (var file in message.Attachments)
            {
                if (file.ContentId is null)
                    File.WriteAllBytes(Path.Combine(PreviewFolder, $"{name}.pdf"), file.Content);
                else
                    html = html.Replace($"cid:{file.ContentId}", $"data:{file.ContentType};base64,{Convert.ToBase64String(file.Content)}");
            }

            File.WriteAllText(Path.Combine(PreviewFolder, $"{name}-{kind.ToString().ToLowerInvariant()}.html"), html);
        }

        return message;
    }

    private static int Pages(EmailMessage message)
    {
        using var stream = new MemoryStream(message.Attachments[0].Content);
        using var document = PdfReader.Open(stream, PdfDocumentOpenMode.Import);

        return document.PageCount;
    }

    [Theory]
    [InlineData("fr")]
    [InlineData("de")]
    [InlineData("it")]
    [InlineData("en")]
    public void Every_language_fits_on_one_page(string language)
    {
        var order = Sample(language);

        Assert.Equal(1, Pages(Compose(language, OrderEmailKind.Invoice, order, Paid(order))));
        Compose(language, OrderEmailKind.Thanks, order, Paid(order));
    }

    [Fact]
    public void Many_items_go_on_on_further_pages()
    {
        var order = Sample("de", 14, 20, 9);
        Assert.Equal(2, Pages(Compose("de-long", OrderEmailKind.Invoice, order, Paid(order, "visa", true))));
        Compose("de-long", OrderEmailKind.Thanks, order, Paid(order, "visa", true));

        var huge = Sample("fr", 80);
        Assert.InRange(Pages(Compose("fr-huge", OrderEmailKind.Invoice, huge, Paid(huge))), 6, 9);
    }

    [Fact]
    public void Extreme_texts_do_not_break_the_invoice()
    {
        var address = OrderAddress.Create("Đorđe-Maximilian", "Jovanović-Štefančić", "Internationale Gesellschaft für ausserordentlich lange Firmennamen in der Westschweiz",
            "Donaudampfschifffahrtsgesellschaftskapitänsmützenfabrikstrasse", "123", "Объект 👶", "1870", "Monthey", null, "FR", null);
        var order = Order.Create(null, "a@example.com", "fr", "CHF", null, null, address, address, null, false, null, null);
        order.AddItem(null, new string('W', 300), new string('i', 150), "1", null, 1249m, 1, 0, 8.1m, 93.59m, 1249m, null);
        order.AddItem(null, "Ligne\r\nbrisée\t👶👶 ½", null, "2", null, 100000m, 10, 0, 0, 0, 1000000m, null);
        order.SetTotals(1001249m, 0, 0, 93.59m, 1001249m, 50m);

        Assert.InRange(Pages(Compose("extreme", OrderEmailKind.Invoice, order, Paid(order))), 1, 2);
    }

    [Theory]
    [InlineData(VatStatus.Unconfirmed, true, "IDE CHE-233.601.153 ")]
    [InlineData(VatStatus.Registered, true, "IDE CHE-233.601.153 TVA ")]
    [InlineData(VatStatus.NotRegistered, false, "IDE CHE-233.601.153 ")]
    public void Vat_is_one_setting(VatStatus status, bool mentionsVat, string companyNumber)
    {
        var order = Sample("fr");
        var html = Compose($"vat-{status}", OrderEmailKind.Invoice, order, Paid(order), status).Html;

        Assert.Equal(mentionsVat, html.Contains("dont TVA 8.1 %") && html.Contains("Total TVA incluse"));
        Assert.Contains(companyNumber + "·", html);

        if (!mentionsVat)
            Assert.DoesNotMatch(new Regex("TVA"), html);
    }

    [Theory]
    [InlineData(1249, "CHF 1'249.00")]
    [InlineData(1234567.895, "CHF 1'234'567.90")]
    [InlineData(0.05, "CHF 0.05")]
    [InlineData(-20, "−CHF 20.00")]
    public void Prices_look_as_in_the_shop(double amount, string expected)
        => Assert.Equal(expected, OrderEmailView.Chf((decimal)amount).Replace('\u00a0', ' '));

    [Fact]
    public void Vat_that_does_not_add_up_is_shown_as_a_total()
    {
        var order = Sample("fr", 3, 0, 9);
        order.SetTotals(138.70m, 0, 9, 9.59m, 147.70m, 0);

        var view = OrderEmailView.Create(order, Paid(order), VatStatus.Unconfirmed);

        var row = Assert.Single(view.Vat);
        Assert.Equal(("dont TVA", "CHF 9.59"), (row.Label, row.Value.Replace('\u00a0', ' ')));
    }

    [Fact]
    public void The_lines_of_an_order_partly_paid_with_a_voucher_add_up()
    {
        var order = Sample("fr");
        order.ApplyVoucher(38.70m);

        var view = OrderEmailView.Create(order, Paid(order), VatStatus.Unconfirmed);

        Assert.Equal(["CHF 138.70", "Offerte", "−CHF 38.70"], view.Totals.Select(t => t.Value.Replace('\u00a0', ' ')));
        Assert.Equal("CHF 100.00", view.Total.Replace('\u00a0', ' '));
    }

    /// <summary>
    /// Resend refuses a repeated try whose content changed, so the same order must always give the same bytes
    /// </summary>
    [Fact]
    public async Task The_same_order_gives_the_same_bytes()
    {
        var order = Sample("fr");
        var payment = Paid(order);

        var first = Compose("same", OrderEmailKind.Invoice, order, payment);
        await Task.Delay(1100);
        var second = Compose("same", OrderEmailKind.Invoice, order, payment);

        Assert.Equal(first.Html, second.Html);
        Assert.True(first.Attachments[0].Content.AsSpan().SequenceEqual(second.Attachments[0].Content), "The PDFs differ.");
    }
}
