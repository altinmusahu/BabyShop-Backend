using System.Net;
using System.Net.Http.Json;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Settings;
using BabyShop.Tests.Support;

namespace BabyShop.Tests;

/// <summary>
/// Without any keys the API starts, and says what is missing
/// </summary>
public class NotConfiguredTests(NotConfiguredTests.Api api) : IClassFixture<NotConfiguredTests.Api>
{
    public class Api : ShopApi
    {
        protected override Dictionary<string, string> Settings => new()
        {
            ["Payrexx:Instance"] = "",
            ["Payrexx:ApiKey"] = "",
            ["Resend:ApiKey"] = ""
        };
    }

    [Fact]
    public async Task Payments_are_off_and_emails_wait()
    {
        var order = await api.AddOrder();

        var answer = await api.Pay(order.Id);
        Assert.Equal((503, "application/problem+json"), (answer.Code, answer.ContentType));
        Assert.Equal(503, (await api.Notify(order.Id)).Code);
        Assert.Equal("none", (await api.Status(order.Id)).Status);

        var payment = Payment.Create(order.Id, PaymentProvider.Payrexx, PaymentMethod.Twint, 46.90m, "CHF", "1");
        await api.AddPayment(payment);
        Assert.Equal("pending", (await api.Status(order.Id)).Status);

        await api.Db(async db =>
        {
            db.OrderEmails.Add(OrderEmail.Create(order.Id, payment.Id, OrderEmailKind.Invoice));

            return await db.SaveChangesAsync();
        });
        await api.SendEmails();

        var email = Assert.Single(await api.Emails(order.Id));
        Assert.Equal((OrderEmailStatus.Pending, 0), (email.Status, email.Attempts));
        Assert.Empty(api.Payrexx.Requests);
        Assert.Equal(0, api.Resend.Requests);
        Assert.Contains(api.Log, line => line.StartsWith("Warning") && line.Contains("Payrexx__ApiKey"));
        Assert.Contains(api.Log, line => line.StartsWith("Warning") && line.Contains("Resend__ApiKey"));
    }
}

public class StatusCacheTests(StatusCacheTests.Api api) : IClassFixture<StatusCacheTests.Api>
{
    public class Api : ShopApi
    {
        protected override Dictionary<string, string> Settings => new() { ["Payrexx:StatusCacheSeconds"] = "60" };
    }

    [Fact]
    public async Task Repeated_questions_reach_Payrexx_once_but_a_notification_always_asks()
    {
        var order = await api.AddOrder();
        await api.Pay(order.Id);
        await api.Status(order.Id);
        FakePayrexx.Pay(api.Payrexx.LatestFor(order.Id));
        var before = api.Payrexx.Requests.Count;

        await api.Status(order.Id);
        await api.Status(order.Id);
        Assert.Equal(before, api.Payrexx.Requests.Count);

        await api.Notify(order.Id);
        Assert.Equal("paid", (await api.Status(order.Id)).Status);
    }
}

public class PaymentAccessTests(ShopApi api) : IClassFixture<ShopApi>
{
    [Fact]
    public async Task Recording_and_listing_payments_is_for_administrators()
    {
        var order = await api.AddOrder();
        var body = new { orderId = order.Id, provider = "Manual", method = "BankTransfer", amount = 46.90m, currency = "CHF" };

        async Task Expect(HttpClient browser, HttpStatusCode create, HttpStatusCode list, HttpStatusCode listAll)
        {
            Assert.Equal(create, (await browser.PostAsJsonAsync("/api/payments", body)).StatusCode);
            Assert.Equal(list, (await browser.GetAsync($"/api/payments?orderId={order.Id}")).StatusCode);
            Assert.Equal(listAll, (await browser.GetAsync("/api/payments")).StatusCode);
        }

        await Expect(api.Browser(), HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized);
        await Expect(api.Browser(await api.AddUser()), HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden);
        await Expect(api.Browser(await api.AddUser(UserRole.Admin)), HttpStatusCode.Created, HttpStatusCode.OK, HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData("fronagency", "fronagency")]
    [InlineData(" fronagency.payrexx.com ", "fronagency")]
    [InlineData("https://fronagency.payrexx.com/", "fronagency")]
    [InlineData("https://fronagency.payrexx.com/de/login", "fronagency")]
    [InlineData(null, "")]
    public void The_name_of_the_account_is_enough(string? instance, string expected)
        => Assert.Equal(expected, new PayrexxSettings { Instance = instance }.InstanceName);
}
