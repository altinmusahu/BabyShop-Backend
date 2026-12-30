using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using BabyShop.Domain.Enums;
using BabyShop.Tests.Support;

namespace BabyShop.Tests;

public class PayrexxWebhookTests(ShopApi api) : IClassFixture<ShopApi>
{
    [Fact]
    public async Task A_forged_notification_does_not_pay_but_a_real_one_does()
    {
        var order = await api.AddOrder();
        await api.Pay(order.Id);

        Assert.Equal(200, (await api.Notify(order.Id)).Code);
        Assert.Equal(OrderPaymentStatus.Unpaid, (await api.Load(order.Id)).PaymentStatus);
        Assert.Empty(await api.Emails(order.Id));

        FakePayrexx.Pay(api.Payrexx.LatestFor(order.Id));

        Assert.Equal(200, (await api.Notify(order.Id)).Code);
        Assert.Equal(OrderPaymentStatus.Paid, (await api.Load(order.Id)).PaymentStatus);
    }

    [Fact]
    public async Task Webhook_and_page_at_the_same_moment_record_it_once()
    {
        for (var round = 0; round < 5; round++)
        {
            var order = await api.AddOrder();
            await api.Pay(order.Id);
            FakePayrexx.Pay(api.Payrexx.LatestFor(order.Id));

            var answers = await Task.WhenAll(api.Notify(order.Id), api.Status(order.Id), api.Notify(order.Id), api.Status(order.Id),
                api.Pay(order.Id), api.Notify(order.Id));

            Assert.True(answers.All(answer => answer.Code == 200), string.Join('\n', api.Log.Where(line => line.StartsWith("Error"))));

            await Task.WhenAll(api.SendEmails(), api.SendEmails(), api.SendEmails());

            Assert.Equal(PaymentStatus.Captured, Assert.Single((await api.Load(order.Id)).Payments).Status);
            Assert.Equal([$"order-invoice/{order.Id}", $"order-thanks/{order.Id}"], api.Resend.To(order.Email).Select(mail => mail.Key));
            Assert.All(await api.Emails(order.Id), email => Assert.Equal((OrderEmailStatus.Sent, 1), (email.Status, email.Attempts)));
        }
    }

    [Fact]
    public async Task A_form_is_read_too()
    {
        var order = await api.AddOrder();
        await api.Pay(order.Id);
        FakePayrexx.Pay(api.Payrexx.LatestFor(order.Id));

        var answer = await api.Notify($"transaction%5Bid%5D=1&transaction%5Binvoice%5D%5BreferenceId%5D={order.Id}", "application/x-www-form-urlencoded");

        Assert.Equal(200, answer.Code);
        Assert.Equal(OrderPaymentStatus.Paid, (await api.Load(order.Id)).PaymentStatus);
    }

    [Theory]
    [InlineData("{\"transaction\":{\"referenceId\":\"shop-42\"}}", 200)]
    [InlineData("{\"transaction\":{\"referenceId\":\"00000000-0000-4000-8000-0000000000ff\"}}", 200)]
    [InlineData("{\"transaction\":{\"referenceId\":42,\"invoice\":[]}}", 200)]
    [InlineData("{\"payout\":{}}", 200)]
    [InlineData("[]", 200)]
    [InlineData("{x", 400)]
    public async Task Notifications_about_something_else(string body, int code) => Assert.Equal(code, (await api.Notify(body)).Code);

    [Fact]
    public async Task A_huge_body_is_refused() => Assert.Equal(413, (await api.Notify(new string('x', 300_000))).Code);

    [Fact]
    public async Task A_refund_is_recorded_and_sends_no_email()
    {
        var order = await api.AddOrder();
        await api.Pay(order.Id);
        var gateway = api.Payrexx.LatestFor(order.Id);
        FakePayrexx.Pay(gateway);
        await api.Notify(order.Id);
        await api.SendEmails();

        gateway["status"] = "partially-refunded";
        await api.Notify(order.Id);
        var refunded = await api.Load(order.Id);
        Assert.Equal((OrderPaymentStatus.PartiallyRefunded, PaymentStatus.PartiallyRefunded),
            (refunded.PaymentStatus, Assert.Single(refunded.Payments).Status));
        Assert.Equal("paid", (await api.Status(order.Id)).Status);

        gateway["status"] = "refunded";
        await api.Notify(order.Id);
        refunded = await api.Load(order.Id);
        Assert.Equal((OrderPaymentStatus.Refunded, PaymentStatus.Refunded, 46.90m),
            (refunded.PaymentStatus, Assert.Single(refunded.Payments).Status, Assert.Single(refunded.Payments).RefundedAmount));

        // A late answer does not undo the refund
        gateway["status"] = "confirmed";
        await api.Notify(order.Id);
        Assert.Equal(OrderPaymentStatus.Refunded, (await api.Load(order.Id)).PaymentStatus);

        await api.SendEmails();
        Assert.Equal(2, api.Resend.To(order.Email).Count);
    }

    [Fact]
    public async Task A_payment_first_seen_as_refunded_sends_no_email()
    {
        var order = await api.AddOrder();
        await api.Pay(order.Id);
        FakePayrexx.Pay(api.Payrexx.LatestFor(order.Id), status: "refunded");

        await api.Notify(order.Id);

        Assert.Equal(OrderPaymentStatus.Refunded, (await api.Load(order.Id)).PaymentStatus);
        Assert.Empty(await api.Emails(order.Id));
    }

    [Fact]
    public async Task The_general_webhook_still_works()
    {
        var response = await api.Browser().PostAsync("/api/payments/webhooks/Stripe",
            new StringContent("{\"eventId\":\"e1\",\"eventType\":\"paid\",\"payload\":\"{}\"}", Encoding.UTF8, "application/json"));

        Assert.True(response.IsSuccessStatusCode);
        Assert.Equal(1, await api.Db(db => Task.FromResult(db.PaymentWebhookEvents.Count(e => e.EventId == "e1"))));
    }
}

public class SignedWebhookTests(SignedWebhookTests.Api api) : IClassFixture<SignedWebhookTests.Api>
{
    public class Api : ShopApi
    {
        protected override Dictionary<string, string> Settings => new() { ["Payrexx:WebhookSecret"] = "signing-key" };
    }

    [Fact]
    public async Task Only_the_right_signature_is_accepted()
    {
        var order = await api.AddOrder();
        await api.Pay(order.Id);
        FakePayrexx.Pay(api.Payrexx.LatestFor(order.Id));

        var body = new JsonObject { ["transaction"] = new JsonObject { ["referenceId"] = order.Id.ToString() } }.ToJsonString();
        var signature = Convert.ToHexString(HMACSHA256.HashData("signing-key"u8, Encoding.UTF8.GetBytes(body))).ToLowerInvariant();

        var lastDigitChanged = signature[..^1] + (signature[^1] == '0' ? '1' : '0');

        foreach (var wrong in new[] { null, "", "ab", "not hex", lastDigitChanged, signature + "00" })
            Assert.Equal(401, (await api.Notify(body, signature: wrong)).Code);

        Assert.Equal(401, (await api.Notify(body + " ", signature: signature)).Code);
        Assert.Equal(OrderPaymentStatus.Unpaid, (await api.Load(order.Id)).PaymentStatus);

        Assert.Equal(200, (await api.Notify(body, signature: signature)).Code);
        Assert.Equal(OrderPaymentStatus.Paid, (await api.Load(order.Id)).PaymentStatus);
    }
}
