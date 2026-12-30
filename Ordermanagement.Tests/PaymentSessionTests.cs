using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Tests.Support;

namespace BabyShop.Tests;

public class PaymentSessionTests(ShopApi api) : IClassFixture<ShopApi>
{
    [Fact]
    public async Task A_guest_pays()
    {
        var order = await api.AddOrder();

        Assert.Equal("none", (await api.Status(order.Id)).Status);

        var session = await api.Pay(order.Id);

        Assert.Equal((200, "redirect"), (session.Code, session.Status));

        var gateway = api.Payrexx.LatestFor(order.Id);
        Assert.Equal((string?)gateway["link"], session.RedirectUrl);
        Assert.Equal(4690, (int)gateway["amount"]!);
        Assert.Equal("CHF", (string?)gateway["currency"]);
        Assert.Equal($"babyin {order.OrderNumber}", (string?)gateway["purpose"]);
        Assert.Equal("fr", (string?)gateway["language"]);
        Assert.Equal(60, (int)gateway["validity"]!);
        Assert.True((bool)gateway["skipResultPage"]!);
        Assert.Equal(["twint"], gateway["pm"]!.AsArray().Select(m => (string)m!));
        Assert.Equal(ShopApi.ReturnUrl(order.Id), (string?)gateway["successRedirectUrl"]);
        Assert.Equal($"{ShopApi.ReturnUrl(order.Id)}?paiement=echec", (string?)gateway["failedRedirectUrl"]);
        Assert.Equal($"{ShopApi.ReturnUrl(order.Id)}?paiement=annule", (string?)gateway["cancelRedirectUrl"]);
        Assert.Equal("Jovanović", (string?)gateway["fields"]!["surname"]!["value"]);
        Assert.Equal("Rue de l’Église 12b", (string?)gateway["fields"]!["street"]!["value"]);
        Assert.Equal(order.Email, (string?)gateway["fields"]!["email"]!["value"]);

        var payment = Assert.Single((await api.Load(order.Id)).Payments);
        Assert.Equal((PaymentProvider.Payrexx, PaymentMethod.Twint, PaymentStatus.Pending, 46.90m, "CHF", ((long)gateway["id"]!).ToString()),
            (payment.Provider, payment.Method, payment.Status, payment.Amount, payment.Currency, payment.ProviderPaymentId));

        Assert.Equal("pending", (await api.Status(order.Id)).Status);

        FakePayrexx.Pay(gateway);

        Assert.Equal("paid", (await api.Status(order.Id)).Status);

        var paid = await api.Load(order.Id);
        payment = Assert.Single(paid.Payments);
        Assert.Equal(OrderPaymentStatus.Paid, paid.PaymentStatus);
        Assert.Equal((PaymentStatus.Captured, "confirmed", "twint"), (payment.Status, payment.ProviderStatus, payment.CardBrand));
        Assert.Equal(new DateTimeOffset(2026, 12, 29, 23, 30, 0, TimeSpan.Zero), payment.CapturedAt);

        // Paying again is not possible
        var again = await api.Pay(order.Id);
        Assert.Equal((200, "paid", null), (again.Code, again.Status, again.RedirectUrl));
        Assert.Equal(1, api.Payrexx.CountFor(order.Id));
    }

    [Fact]
    public async Task An_order_of_an_account_is_only_for_its_owner_and_administrators()
    {
        var owner = await api.AddUser();
        var order = await api.AddOrder(owner.Id);
        var strangers = new[] { api.Browser(), api.Browser(await api.AddUser()), api.Browser(await api.AddUser(UserRole.Staff)) };

        foreach (var stranger in strangers)
        {
            Assert.Contains((await api.Pay(order.Id, browser: stranger)).Code, new[] { 401, 403 });
            Assert.Contains((await api.Status(order.Id, stranger)).Code, new[] { 401, 403 });
        }

        Assert.Empty((await api.Load(order.Id)).Payments);
        Assert.Equal(0, api.Payrexx.CountFor(order.Id));

        Assert.Equal("redirect", (await api.Pay(order.Id, browser: api.Browser(owner))).Status);
        Assert.Equal("pending", (await api.Status(order.Id, api.Browser(owner))).Status);
        Assert.Equal("pending", (await api.Status(order.Id, api.Browser(await api.AddUser(UserRole.Admin)))).Status);

        // The webhook is nobody's session and still records it
        FakePayrexx.Pay(api.Payrexx.LatestFor(order.Id));
        Assert.Equal(200, (await api.Notify(order.Id)).Code);
        Assert.Equal(OrderPaymentStatus.Paid, (await api.Load(order.Id)).PaymentStatus);
        Assert.Contains((await api.Status(order.Id)).Code, new[] { 401, 403 });
    }

    [Theory]
    [InlineData("https://evil.example/fr/commande/merci/{id}")]
    [InlineData("https://babyin.shop.evil.example/fr/commande/merci/{id}")]
    [InlineData("https://babyin.shop@evil.example/fr/commande/merci/{id}")]
    [InlineData("https://user@babyin.shop/fr/commande/merci/{id}")]
    [InlineData("https://babyin.shop:8443/fr/commande/merci/{id}")]
    [InlineData("http://babyin.shop/fr/commande/merci/{id}")]
    [InlineData("http://localhost:5174/fr/commande/merci/{id}")]
    [InlineData("https://babyin.shop/es/commande/merci/{id}")]
    [InlineData("https://babyin.shop/fr/panier")]
    [InlineData("https://babyin.shop/fr/commande/merci/{id}/x")]
    [InlineData("https://babyin.shop/fr/commande/merci/00000000-0000-4000-8000-000000000001")]
    [InlineData("/fr/commande/merci/{id}")]
    [InlineData("javascript:alert(1)")]
    [InlineData("")]
    public async Task Another_return_address_is_refused(string returnUrl)
    {
        var order = await api.AddOrder();

        var answer = await api.Pay(order.Id, returnUrl: returnUrl.Replace("{id}", order.Id.ToString()));

        Assert.Equal((400, "application/problem+json"), (answer.Code, answer.ContentType));
        Assert.Empty((await api.Load(order.Id)).Payments);
    }

    [Fact]
    public async Task The_query_of_the_return_address_is_dropped()
    {
        var order = await api.AddOrder();

        await api.Pay(order.Id, returnUrl: ShopApi.ReturnUrl(order.Id, "de") + "?paiement=echec#x");

        var gateway = api.Payrexx.LatestFor(order.Id);
        Assert.Equal(ShopApi.ReturnUrl(order.Id, "de"), (string?)gateway["successRedirectUrl"]);
        Assert.Equal("de", (string?)gateway["language"]);
    }

    [Theory]
    [InlineData("Invoice")]
    [InlineData("GiftCard")]
    [InlineData("twint")]
    [InlineData(null)]
    public async Task Other_payment_methods_are_not_available_online(string? method)
    {
        var order = await api.AddOrder();

        var answer = await api.Pay(order.Id, method);

        Assert.Equal((422, "application/problem+json"), (answer.Code, answer.ContentType));
        Assert.Empty((await api.Load(order.Id)).Payments);
    }

    [Theory]
    [InlineData("{x")]
    [InlineData("null")]
    [InlineData("")]
    [InlineData("{\"method\":5}")]
    public async Task An_unreadable_body_is_refused(string body)
    {
        var order = await api.AddOrder();

        var answer = await Answer.Read(await api.Browser().PostAsync($"/api/orders/{order.Id}/payment-session",
            new StringContent(body, Encoding.UTF8, "application/json")));

        Assert.Equal((400, "application/problem+json"), (answer.Code, answer.ContentType));
    }

    [Fact]
    public async Task Unknown_cancelled_and_free_orders_cannot_be_paid()
    {
        Assert.Equal(404, (await api.Pay(Guid.NewGuid())).Code);
        Assert.Equal(404, (await api.Status(Guid.NewGuid())).Code);

        var cancelled = await api.AddOrder(change: o => o.ChangeStatus(OrderStatus.Cancelled, null, null));
        var answer = await api.Pay(cancelled.Id);
        Assert.Equal((409, "application/problem+json"), (answer.Code, answer.ContentType));

        var paidWithVoucher = await api.AddOrder(change: o => o.ApplyVoucher(o.AmountDue));
        Assert.Equal(409, (await api.Pay(paidWithVoucher.Id)).Code);
    }

    [Fact]
    public async Task Only_what_a_voucher_did_not_pay_is_charged()
    {
        var order = await api.AddOrder(change: o => o.ApplyVoucher(20.05m));

        await api.Pay(order.Id);

        Assert.Equal(2685, (int)api.Payrexx.LatestFor(order.Id)["amount"]!);
        Assert.Equal(26.85m, Assert.Single((await api.Load(order.Id)).Payments).Amount);
    }

    [Fact]
    public async Task Declined_then_paid_again_with_any_method()
    {
        var order = await api.AddOrder();
        await api.Pay(order.Id, "Card");
        var declined = api.Payrexx.LatestFor(order.Id);
        declined["status"] = "declined";

        Assert.Equal("failed", (await api.Status(order.Id)).Status);
        Assert.Equal(PaymentStatus.Pending, Assert.Single((await api.Load(order.Id)).Payments).Status);

        Assert.Equal("redirect", (await api.Pay(order.Id, "Any")).Status);

        // The first page is closed, so the order cannot be paid twice
        var second = api.Payrexx.LatestFor(order.Id);
        Assert.Equal(1, api.Payrexx.CountFor(order.Id));
        Assert.NotEqual((long)declined["id"]!, (long)second["id"]!);
        Assert.Null(second["pm"]);
        Assert.Equal("pending", (await api.Status(order.Id)).Status);

        FakePayrexx.Pay(second, "visa");

        Assert.Equal("paid", (await api.Status(order.Id)).Status);
        var paid = await api.Load(order.Id);
        Assert.Equal([PaymentStatus.Cancelled, PaymentStatus.Captured], paid.Payments.OrderBy(p => p.CreatedAt).Select(p => p.Status));
        Assert.Equal(2, (await api.Emails(order.Id)).Count);
    }

    [Fact]
    public async Task A_page_paid_in_the_meantime_is_found_before_a_new_one_opens()
    {
        var order = await api.AddOrder();
        await api.Pay(order.Id);
        FakePayrexx.Pay(api.Payrexx.LatestFor(order.Id));

        var answer = await api.Pay(order.Id, "Any");

        Assert.Equal(("paid", null), (answer.Status, answer.RedirectUrl));
        Assert.Equal(1, api.Payrexx.CountFor(order.Id));
        Assert.Equal(OrderPaymentStatus.Paid, (await api.Load(order.Id)).PaymentStatus);
    }

    [Fact]
    public async Task A_replaced_page_that_was_paid_after_all_still_counts()
    {
        var order = await api.AddOrder();
        await api.Pay(order.Id);
        var first = api.Payrexx.LatestFor(order.Id);
        await api.Pay(order.Id);
        api.Payrexx.Gateways[(long)first["id"]!] = first;
        FakePayrexx.Pay(first);

        Assert.Equal("paid", (await api.Status(order.Id)).Status);
        Assert.Equal(OrderPaymentStatus.Paid, (await api.Load(order.Id)).PaymentStatus);
    }

    [Fact]
    public async Task Two_requests_at_once_share_one_page()
    {
        var order = await api.AddOrder();

        var answers = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => api.Pay(order.Id)));

        var link = (string?)api.Payrexx.LatestFor(order.Id)["link"];
        Assert.Equal(1, api.Payrexx.CountFor(order.Id));
        Assert.Single((await api.Load(order.Id)).Payments, p => p.Status == PaymentStatus.Pending);
        Assert.Contains(answers, answer => answer.RedirectUrl == link);
        Assert.All(answers, answer => Assert.Equal((200, "redirect"), (answer.Code, answer.Status)));
    }

    [Fact]
    public async Task Methods_the_account_lacks_are_left_out()
    {
        var order = await api.AddOrder();

        await api.Pay(order.Id, "Card");
        Assert.Equal(["visa", "mastercard"], api.Payrexx.LatestFor(order.Id)["pm"]!.AsArray().Select(m => (string)m!));

        await api.Pay(order.Id, "ApplePay");
        Assert.Null(api.Payrexx.LatestFor(order.Id)["pm"]);
        Assert.Contains((await api.Load(order.Id)).Payments, p => p is { Status: PaymentStatus.Pending, Method: PaymentMethod.Card });

        await api.Pay(order.Id, "PostFinance");
        Assert.Equal(["post-finance-pay"], api.Payrexx.LatestFor(order.Id)["pm"]!.AsArray().Select(m => (string)m!));
        Assert.Contains((await api.Load(order.Id)).Payments, p => p is { Status: PaymentStatus.Pending, Method: PaymentMethod.PostFinance });
    }

    [Fact]
    public async Task A_gateway_of_another_order_or_amount_is_refused()
    {
        var order = await api.AddOrder();
        var other = await api.AddOrder();
        await api.Pay(other.Id);
        var othersGateway = api.Payrexx.LatestFor(other.Id);
        FakePayrexx.Pay(othersGateway);

        await api.AddPayment(Payment.Create(order.Id, PaymentProvider.Payrexx, PaymentMethod.Twint, 46.90m, "CHF", "777"));
        var cheap = new JsonObject { ["id"] = 777L, ["referenceId"] = order.Id.ToString(), ["amount"] = 100, ["currency"] = "CHF" };
        FakePayrexx.Pay(cheap);
        api.Payrexx.Gateways[777] = cheap;

        await api.Db(async db =>
        {
            // The row of the other order moves to this one: its Gateway names the other order
            db.Payments.RemoveRange(db.Payments.Where(p => p.OrderId == other.Id));
            await db.SaveChangesAsync();
            db.Payments.Add(Payment.Create(order.Id, PaymentProvider.Manual, PaymentMethod.Twint, 46.90m, "CHF",
                $"payrexx:{othersGateway["id"]}"));

            return await db.SaveChangesAsync();
        });

        Assert.Equal("failed", (await api.Status(order.Id)).Status);
        Assert.Equal(200, (await api.Notify(order.Id)).Code);

        cheap["amount"] = 4690;
        cheap["currency"] = "EUR";
        Assert.Equal("failed", (await api.Status(order.Id)).Status);

        var unpaid = await api.Load(order.Id);
        Assert.Equal(OrderPaymentStatus.Unpaid, unpaid.PaymentStatus);
        Assert.All(unpaid.Payments, p => Assert.Equal(PaymentStatus.Pending, p.Status));

        // Paying again works, and the page of the other order is not deleted
        Assert.Equal("redirect", (await api.Pay(order.Id)).Status);
        Assert.True(api.Payrexx.Gateways.ContainsKey((long)othersGateway["id"]!));
    }

    [Fact]
    public async Task Payments_stored_by_the_old_node_server_are_still_read()
    {
        var order = await api.AddOrder();
        await api.AddPayment(Payment.Create(order.Id, PaymentProvider.Manual, PaymentMethod.Twint, 46.90m, "CHF", "payrexx:40308481"));
        var gateway = new JsonObject { ["id"] = 40308481L, ["referenceId"] = order.Id.ToString(), ["amount"] = 4690, ["currency"] = "CHF" };
        FakePayrexx.Pay(gateway, mode: "TEST");
        api.Payrexx.Gateways[40308481] = gateway;

        Assert.Equal("paid", (await api.Status(order.Id)).Status);

        var paid = await api.Load(order.Id);
        Assert.Equal(OrderPaymentStatus.Paid, paid.PaymentStatus);
        Assert.Equal("confirmed (test)", Assert.Single(paid.Payments).ProviderStatus);
        Assert.Equal(2, (await api.Emails(order.Id)).Count);
    }

    [Fact]
    public async Task Other_payments_are_not_online_payments()
    {
        var order = await api.AddOrder();
        await api.AddPayment(Payment.Create(order.Id, PaymentProvider.Manual, PaymentMethod.BankTransfer, 46.90m, "CHF", null));

        Assert.Equal("none", (await api.Status(order.Id)).Status);
    }
}

/// <summary>
/// These tests break Payrexx for everyone, so they have their own API
/// </summary>
public class PayrexxDownTests(ShopApi api) : IClassFixture<ShopApi>
{
    public static TheoryData<string> Failures => ["500", "html", "error", "empty", "timeout", "unreachable"];

    [Theory]
    [MemberData(nameof(Failures))]
    public async Task Nothing_is_stored(string failure)
    {
        var order = await api.AddOrder();
        api.Payrexx.Override = _ => Fail(failure);

        try
        {
            var answer = await api.Pay(order.Id);

            Assert.Equal((502, "application/problem+json"), (answer.Code, answer.ContentType));
            Assert.Empty((await api.Load(order.Id)).Payments);
        }
        finally
        {
            api.Payrexx.Override = null;
        }

        // With an earlier page, its customer is not told "not paid", and Payrexx is asked to notify again
        await api.Pay(order.Id);
        api.Payrexx.Override = _ => Fail(failure);

        try
        {
            Assert.Equal(502, (await api.Status(order.Id)).Code);
            Assert.Equal(502, (await api.Notify(order.Id)).Code);
            Assert.Equal(502, (await api.Pay(order.Id)).Code);
        }
        finally
        {
            api.Payrexx.Override = null;
        }

        Assert.Equal("pending", (await api.Status(order.Id)).Status);
        Assert.DoesNotContain(api.Log, line => line.Contains(FakePayrexx.ApiKey) || line.Contains(order.Email));
    }

    [Fact]
    public async Task A_page_that_cannot_be_deleted_does_not_stop_the_customer()
    {
        var order = await api.AddOrder();
        await api.Pay(order.Id);
        var first = api.Payrexx.LatestFor(order.Id);
        api.Payrexx.Override = request => request.Method == HttpMethod.Delete ? Fail("500") : null;

        try
        {
            Assert.Equal("redirect", (await api.Pay(order.Id)).Status);

            // Still open, so it is still watched
            FakePayrexx.Pay(first);
            Assert.Equal("paid", (await api.Pay(order.Id)).Status);
        }
        finally
        {
            api.Payrexx.Override = null;
        }
    }

    private static HttpResponseMessage Fail(string failure) => failure switch
    {
        "500" => FakePayrexx.Json(HttpStatusCode.InternalServerError, new { }),
        "html" => new HttpResponseMessage(HttpStatusCode.Forbidden) { Content = new StringContent("<html>Forbidden</html>") },
        "error" => FakePayrexx.Json(HttpStatusCode.OK, new { status = "error", message = "No data for customer someone@example.com" }),
        "empty" => FakePayrexx.Json(HttpStatusCode.OK, new { status = "success", data = Array.Empty<object>() }),
        "timeout" => throw new TaskCanceledException("Timeout"),
        _ => throw new HttpRequestException("Connection refused")
    };
}

/// <summary>
/// The list of methods is remembered, so this needs an API that never read it
/// </summary>
public class PaymentMethodListTests(ShopApi api) : IClassFixture<ShopApi>
{
    [Fact]
    public async Task Without_the_list_of_methods_the_page_offers_all()
    {
        var order = await api.AddOrder();
        api.Payrexx.Override = request => request.RequestUri!.AbsolutePath.Contains("PaymentMethod") ? FakePayrexx.Json(HttpStatusCode.InternalServerError, new { }) : null;

        try
        {
            Assert.Equal("redirect", (await api.Pay(order.Id)).Status);
            Assert.Null(api.Payrexx.LatestFor(order.Id)["pm"]);
        }
        finally
        {
            api.Payrexx.Override = null;
        }
    }
}
