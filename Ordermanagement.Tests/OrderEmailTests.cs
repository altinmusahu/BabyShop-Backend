using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.RegularExpressions;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Tests.Support;

namespace BabyShop.Tests;

public class OrderEmailTests(ShopApi api) : IClassFixture<ShopApi>
{
    private async Task<Order> PaidOrder(string language = "fr", string mode = "LIVE", string brand = "twint", Order? order = null)
    {
        order ??= TestOrders.Create(language: language);
        await api.Db(async db =>
        {
            db.Orders.Add(order);

            return await db.SaveChangesAsync();
        });
        await api.Pay(order.Id);
        FakePayrexx.Pay(api.Payrexx.LatestFor(order.Id), brand, mode);
        Assert.Equal(200, (await api.Notify(order.Id)).Code);

        return order;
    }

    [Theory]
    [InlineData("fr", "Votre facture BB-", "Merci pour votre commande, Zoé !", "Facture-BB-")]
    [InlineData("de", "Ihre Rechnung BB-", "Danke für Ihre Bestellung, Zoé!", "Rechnung-BB-")]
    [InlineData("it", "La sua fattura BB-", "Grazie per il suo ordine, Zoé!", "Fattura-BB-")]
    [InlineData("en", "Your invoice BB-", "Thank you for your order, Zoé!", "Invoice-BB-")]
    [InlineData("rm", "Votre facture BB-", "Merci pour votre commande, Zoé !", "Facture-BB-")]
    public async Task A_paid_order_sends_the_invoice_and_the_thank_you(string language, string invoiceSubject, string thanksSubject, string file)
    {
        var order = await PaidOrder(language);

        // Nothing is sent while the payment is recorded
        Assert.Empty(api.Resend.To(order.Email));

        await api.SendEmails();
        await api.Notify(order.Id);
        await api.SendEmails();

        var mails = api.Resend.To(order.Email);
        Assert.Equal([$"order-invoice/{order.Id}", $"order-thanks/{order.Id}"], mails.Select(m => m.Key));
        var (invoice, thanks) = (mails[0], mails[1]);

        Assert.Equal(invoiceSubject + order.OrderNumber, invoice.Subject);
        Assert.Equal(thanksSubject, thanks.Subject);
        Assert.All(mails, mail =>
        {
            Assert.Equal("babyin <info@babyin.shop>", (string?)mail.Body["from"]);
            Assert.Equal("info@babyin.shop", (string?)mail.Body["reply_to"]);
            Assert.DoesNotMatch(new Regex(@"\{\w+\}(?![^<]*</style>)"), mail.Html);
        });

        Assert.Equal([null, "logo"], invoice.Attachments.Select(a => (string?)a!["content_id"]));
        Assert.Equal(["logo", "heart"], thanks.Attachments.Select(a => (string?)a!["content_id"]));
        Assert.Equal($"{file}{order.OrderNumber}.pdf", (string?)invoice.Attachments[0]!["filename"]);
        Assert.StartsWith("%PDF-", Encoding.ASCII.GetString(Convert.FromBase64String((string)invoice.Attachments[0]!["content"]!)));
        Assert.Contains("TWINT", invoice.Html);
        Assert.Contains("CHF 46.90", invoice.Html.Replace('\u00a0', ' '));
        // Paid at 00:30 in Switzerland, which is still the day before in UTC
        Assert.Contains("30.12.2026", invoice.Html);
    }

    [Fact]
    public async Task A_test_payment_is_marked()
    {
        var order = await PaidOrder(mode: "TEST");
        await api.SendEmails();

        Assert.All(api.Resend.To(order.Email), mail =>
        {
            Assert.StartsWith("[TEST] ", mail.Subject);
            Assert.Contains("TEST – aucun paiement réel", mail.Html);
        });
    }

    [Fact]
    public async Task What_people_typed_is_never_html()
    {
        const string evil = "<img src=x onerror=\"a('&')\">";
        var order = TestOrders.Create(billing: TestOrders.Address(evil + "\r\n", evil, evil), shipping: TestOrders.Address(evil, evil, evil),
            shippingMethod: evil);
        order.AddItem(null, evil, evil, "sku", null, 1, 1, 0, 8.1m, 0, 1, null);

        await PaidOrder(order: order);
        await api.SendEmails();

        var mails = api.Resend.To(order.Email);
        Assert.Equal(2, mails.Count);
        Assert.All(mails, mail =>
        {
            Assert.DoesNotContain("<img src=x", mail.Html);
            Assert.Contains("&lt;img src=x onerror=&quot;a(&#39;&amp;&#39;)&quot;&gt;", mail.Html);
            Assert.DoesNotContain(mail.Subject, char.IsControl);
        });
    }

    [Fact]
    public async Task An_administrator_can_send_them_again()
    {
        var order = await PaidOrder();
        await api.SendEmails();
        var url = $"/api/orders/{order.Id}/emails";
        var admin = api.Browser(await api.AddUser(UserRole.Admin));

        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Browser().PostAsync(url, null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await api.Browser(await api.AddUser()).PostAsync(url, null)).StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, (await admin.PostAsync(url, null)).StatusCode);

        // Pressed twice before it was sent: still one more of each
        Assert.Equal(HttpStatusCode.Accepted, (await admin.PostAsync(url, null)).StatusCode);
        await api.SendEmails();

        Assert.Equal([$"order-invoice/{order.Id}", $"order-invoice/{order.Id}/1", $"order-thanks/{order.Id}", $"order-thanks/{order.Id}/1"],
            api.Resend.To(order.Email).Select(m => m.Key));

        var list = (await Answer.Read(await admin.GetAsync(url))).Body!.AsArray();
        Assert.Equal(["Sent", "Sent"], list.Select(e => (string)e!["status"]!));
    }

    [Fact]
    public async Task An_unpaid_order_has_no_invoice_to_send()
    {
        var order = await api.AddOrder();
        var admin = api.Browser(await api.AddUser(UserRole.Admin));

        Assert.Equal(HttpStatusCode.Conflict, (await admin.PostAsync($"/api/orders/{order.Id}/emails", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.PostAsync($"/api/orders/{Guid.NewGuid()}/emails", null)).StatusCode);
    }
}

/// <summary>
/// These tests break Resend for everyone, so they have their own API
/// </summary>
public class ResendDownTests(ShopApi api) : IClassFixture<ShopApi>
{
    private async Task<Order> PaidOrder()
    {
        var order = await api.AddOrder();
        await api.Pay(order.Id);
        FakePayrexx.Pay(api.Payrexx.LatestFor(order.Id));
        Assert.Equal("paid", (await api.Status(order.Id)).Status);

        return order;
    }

    [Theory]
    [InlineData(500)]
    [InlineData(429)]
    [InlineData(409)]
    [InlineData(0)]
    public async Task It_is_tried_again_and_arrives_once(int code)
    {
        var order = await PaidOrder();
        api.Resend.Override = _ => code == 0
            ? throw new HttpRequestException("Connection refused")
            : FakePayrexx.Json((HttpStatusCode)code, new { name = "concurrent_idempotent_requests", message = $"No, {order.Email}" });

        await api.SendEmails();
        await api.SendEmails();

        Assert.All(await api.Emails(order.Id), email =>
        {
            // The second call found nothing due: it waits before trying again
            Assert.Equal((OrderEmailStatus.Pending, 1), (email.Status, email.Attempts));
            Assert.True(email.NextAttemptAt > DateTimeOffset.UtcNow);
            Assert.DoesNotContain(order.Email, email.LastError);
        });
        Assert.Equal(OrderPaymentStatus.Paid, (await api.Load(order.Id)).PaymentStatus);

        api.Resend.Override = null;
        await api.SkipWaiting();
        await api.SendEmails();
        await api.SkipWaiting();
        await api.SendEmails();

        Assert.Equal(2, api.Resend.To(order.Email).Count);
        Assert.All(await api.Emails(order.Id), email => Assert.Equal((OrderEmailStatus.Sent, null), (email.Status, email.LastError)));
        Assert.DoesNotContain(api.Log, line => line.Contains(order.Email) || line.Contains(FakeResend.ApiKey));
    }

    [Fact]
    public async Task An_answer_that_got_lost_does_not_send_it_twice()
    {
        var order = await PaidOrder();
        await api.SendEmails();

        // As if the API had stopped right after Resend accepted them
        await api.Db(async db =>
        {
            foreach (var email in db.OrderEmails.Where(e => e.OrderId == order.Id))
                db.Entry(email).Property(e => e.Status).CurrentValue = OrderEmailStatus.Pending;

            return await db.SaveChangesAsync();
        });
        await api.SkipWaiting();
        await api.SendEmails();

        Assert.Equal(2, api.Resend.To(order.Email).Count);
        Assert.All(await api.Emails(order.Id), email => Assert.Equal(OrderEmailStatus.Sent, email.Status));
    }

    [Fact]
    public async Task A_wrong_setup_keeps_them_until_it_is_fixed()
    {
        var order = await PaidOrder();
        api.Resend.Override = _ => FakePayrexx.Json(HttpStatusCode.Forbidden, new { message = "The babyin.shop domain is not verified." });

        await api.SendEmails();
        await api.SkipWaiting();
        await api.SendEmails();

        Assert.All(await api.Emails(order.Id), email =>
        {
            Assert.Equal((OrderEmailStatus.Failed, 1), (email.Status, email.Attempts));
            Assert.Contains("not verified", email.LastError);
        });
        Assert.Contains(api.Log, line => line.StartsWith("Error") && line.Contains("not verified") && line.Contains(order.Id.ToString()));

        api.Resend.Override = null;
        var admin = api.Browser(await api.AddUser(UserRole.Admin));
        var answer = await admin.PostAsync("/api/orders/emails/retry-failed", null);
        Assert.Equal(2, (int)(await Answer.Read(answer)).Body!["count"]!);
        await api.SendEmails();

        Assert.Equal(2, api.Resend.To(order.Email).Count);
    }
}

public class OrderEmailBackgroundTests(OrderEmailBackgroundTests.Api api) : IClassFixture<OrderEmailBackgroundTests.Api>
{
    public class Api : ShopApi
    {
        protected override bool RunsBackgroundService => true;
    }

    [Fact]
    public async Task Emails_go_out_by_themselves()
    {
        var order = await api.AddOrder();
        await api.Pay(order.Id);
        FakePayrexx.Pay(api.Payrexx.LatestFor(order.Id));
        await api.Notify(order.Id);

        for (var i = 0; i < 150 && api.Resend.To(order.Email).Count < 2; i++)
            await Task.Delay(100);

        Assert.Equal(2, api.Resend.To(order.Email).Count);
    }
}
