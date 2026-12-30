using System.Net;
using System.Net.Http.Json;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Services;
using BabyShop.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Tests;

public class StockAlertTests(ShopApi api) : IClassFixture<ShopApi>
{
    private static string NewEmail() => $"{Guid.NewGuid():N}@example.com";

    private async Task<Answer> Ask(Guid variantId, string? email, string? language = "fr")
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"/api/variants/{variantId}/stock-alerts") { Content = JsonContent.Create(new { email }) };

        if (language is not null)
            request.Headers.Add("Accept-Language", language);

        return await Answer.Read(await api.Browser().SendAsync(request));
    }

    private Task<List<StockAlert>> Alerts(string email) => api.Db(db => db.StockAlerts.AsNoTracking().Where(a => a.Email == email).ToListAsync());

    private async Task Deliver(Guid variantId, int quantity = 1)
    {
        var admin = api.Browser(await api.AddUser(UserRole.Admin));
        var answer = await admin.PostAsJsonAsync($"/api/variants/{variantId}/stock/adjustments", new { quantityChange = quantity, type = "Adjustment" });
        answer.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task A_guest_gets_one_email_when_the_variant_is_back()
    {
        var variant = await api.AddVariant();
        var (email, other) = (NewEmail(), NewEmail());

        Assert.Equal(204, (await Ask(variant.Id, $" {email.ToUpperInvariant()} ")).Code);
        Assert.Equal(204, (await Ask(variant.Id, other)).Code);

        await api.SendEmails();
        Assert.Empty(api.Resend.To(email));

        await Deliver(variant.Id);
        await api.SendEmails();
        await api.SendEmails();

        var mail = Assert.Single(api.Resend.To(email));
        Assert.Single(api.Resend.To(other));
        Assert.Equal("De retour en stock : Body", mail.Subject);
        Assert.Contains($"href=\"https://babyin.shop/fr/p/{variant.ProductId}\"", mail.Html);
        Assert.Contains("62 · Bleu", mail.Html);
        Assert.DoesNotContain("{", mail.Html[mail.Html.IndexOf("</style>", StringComparison.Ordinal)..]);
        Assert.Equal(StockAlertStatus.Sent, Assert.Single(await Alerts(email)).Status);

        // Sold out again: whoever wants another e-mail has to ask again
        await Deliver(variant.Id, -1);
        await Deliver(variant.Id);
        await api.SendEmails();
        Assert.Single(api.Resend.To(email));

        await Deliver(variant.Id, -1);
        Assert.Equal(204, (await Ask(variant.Id, email)).Code);
        await Deliver(variant.Id);
        await api.SendEmails();
        Assert.Equal(2, api.Resend.To(email).Count);
    }

    [Fact]
    public async Task Asking_many_times_at_once_gives_one_email()
    {
        var variant = await api.AddVariant();
        var email = NewEmail();

        var answers = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Ask(variant.Id, email)));

        Assert.All(answers, answer => Assert.Equal(204, answer.Code));
        Assert.Single(await Alerts(email));

        // Two instances of the API send at the same moment
        await Deliver(variant.Id);
        await Task.WhenAll(api.SendEmails(), api.SendEmails(), api.SendEmails());
        Assert.Single(api.Resend.To(email));
    }

    [Fact]
    public async Task Many_people_waiting_are_served_in_several_rounds()
    {
        var variant = await api.AddVariant();
        var emails = Enumerable.Range(0, 25).Select(_ => NewEmail()).ToList();
        await Task.WhenAll(emails.Select(email => Ask(variant.Id, email)));
        await Deliver(variant.Id);

        await using var scope = api.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IStockAlertService>();

        Assert.True(await service.SendDueAlerts(CancellationToken.None));
        Assert.False(await service.SendDueAlerts(CancellationToken.None));
        Assert.All(emails, email => Assert.Single(api.Resend.To(email)));
    }

    [Fact]
    public async Task A_cancelled_order_brings_the_stock_back()
    {
        var variant = await api.AddVariant();
        var email = NewEmail();
        var order = await api.AddOrder(change: o => o.AddItem(variant.Id, "Body", null, "sku", null, 1, 1, 0, 8.1m, 0, 1, null));
        await Ask(variant.Id, email);

        await using (var scope = api.Services.CreateAsyncScope())
            await scope.ServiceProvider.GetRequiredService<IOrderService>()
                .ChangeStatus(order.Id, new ChangeOrderStatusRequestDto(OrderStatus.Cancelled, null, null), CancellationToken.None);

        await api.SendEmails();
        Assert.Single(api.Resend.To(email));
    }

    [Theory]
    [InlineData("de", "de", "Wieder an Lager: Body (de)")]
    [InlineData("de-CH,fr;q=0.8", "de", "Wieder an Lager: Body (de)")]
    [InlineData("rm, fr;q=0.5, it;q=0.9", "it", "Di nuovo disponibile: Body")]
    [InlineData("en", "en", "Back in stock: Body")]
    [InlineData("rm", "fr", "De retour en stock : Body")]
    [InlineData(null, "fr", "De retour en stock : Body")]
    public async Task The_email_is_in_the_customers_language(string? header, string language, string subject)
    {
        var variant = await api.AddVariant();
        var email = NewEmail();

        await Ask(variant.Id, email, header);
        await Deliver(variant.Id);
        await api.SendEmails();

        var mail = Assert.Single(api.Resend.To(email));
        Assert.Equal(subject, mail.Subject);
        Assert.Contains($"<html lang=\"{language}\">", mail.Html);
        Assert.Contains($"/{language}/p/{variant.ProductId}", mail.Html);

        if (Environment.GetEnvironmentVariable("EMAIL_PREVIEW_DIR") is { } folder)
            await File.WriteAllTextAsync(Path.Combine(folder, $"stock-alert-{language}.html"),
                mail.Html.Replace("cid:logo", $"data:image/png;base64,{(string)mail.Attachments[0]!["content"]!}"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("zoe")]
    [InlineData("zoe@localhost")]
    [InlineData("Zoé <zoe@example.com>")]
    [InlineData("zoe@example.com, max@example.com")]
    [InlineData("zoe@example.com\r\nBcc: max@example.com")]
    public async Task An_address_that_is_not_one_is_refused(string? email)
        => Assert.Equal((400, "application/problem+json"), await CodeAndType(await api.AddVariant(), email));

    private async Task<(int, string?)> CodeAndType(ProductVariant variant, string? email)
    {
        var answer = await Ask(variant.Id, email);

        return (answer.Code, answer.ContentType);
    }

    [Fact]
    public async Task A_variant_in_stock_or_unknown_is_refused()
    {
        var email = NewEmail();

        Assert.Equal(400, (await Ask((await api.AddVariant(3)).Id, email)).Code);
        Assert.Equal(404, (await Ask(Guid.NewGuid(), email)).Code);
        Assert.Empty(await Alerts(email));
    }

    [Fact]
    public async Task One_address_cannot_be_signed_up_for_the_whole_shop()
    {
        var email = NewEmail();
        var variant = await api.AddVariant();

        await api.Db(async db =>
        {
            for (var i = 0; i < 20; i++)
                db.StockAlerts.Add(StockAlert.Create((await api.AddVariant()).Id, email, "fr"));

            return await db.SaveChangesAsync();
        });

        Assert.Equal(400, (await Ask(variant.Id, email)).Code);
        Assert.Equal(20, (await Alerts(email)).Count);
    }

    [Fact]
    public async Task A_product_name_is_never_html()
    {
        var variant = await api.AddVariant(name: "<img src=x>\r\nBody", size: "<b>62</b>");
        var email = NewEmail();

        await Ask(variant.Id, email);
        await Deliver(variant.Id);
        await api.SendEmails();

        var mail = Assert.Single(api.Resend.To(email));
        Assert.DoesNotContain("<img src=x", mail.Html);
        Assert.DoesNotContain("<b>62", mail.Html);
        Assert.DoesNotContain(mail.Subject, char.IsControl);
    }
}

/// <summary>
/// These tests break Resend for everyone, so they have their own API
/// </summary>
public class StockAlertResendDownTests(ShopApi api) : IClassFixture<ShopApi>
{
    [Fact]
    public async Task An_alert_is_not_lost_when_resend_fails()
    {
        var variant = await api.AddVariant();
        const string email = "zoe@example.com";
        await api.Browser().PostAsJsonAsync($"/api/variants/{variant.Id}/stock-alerts", new { email });
        await SetStock(variant.Id, 1);

        // Down: tried again later
        api.Resend.Override = _ => FakePayrexx.Json(HttpStatusCode.InternalServerError, new { message = "down" });
        await api.SendEmails();
        Assert.Equal((StockAlertStatus.Waiting, 1), await State());

        // Refused, as with a domain that is not verified yet: kept until an administrator retries
        await SkipWaiting();
        api.Resend.Override = _ => FakePayrexx.Json(HttpStatusCode.Forbidden, new { message = "The domain is not verified" });
        await api.SendEmails();
        Assert.Equal((StockAlertStatus.Failed, 2), await State());

        api.Resend.Override = null;
        await api.SendEmails();
        Assert.Empty(api.Resend.To(email));

        var admin = api.Browser(await api.AddUser(UserRole.Admin));
        var answer = await Answer.Read(await admin.PostAsync("/api/orders/emails/retry-failed", null));
        Assert.Equal(1, (int)answer.Body!["count"]!);

        await api.SendEmails();
        await api.SendEmails();
        Assert.Single(api.Resend.To(email));
        Assert.DoesNotContain(api.Log, line => line.Contains(email) && !line.Contains("Executed DbCommand"));
    }

    private Task<(StockAlertStatus, int)> State() => api.Db(async db =>
    {
        var alert = await db.StockAlerts.AsNoTracking().SingleAsync();

        return (alert.Status, alert.Attempts);
    });

    private Task SetStock(Guid variantId, int quantity) => api.Db(db => db.StockItems.Where(s => s.ProductVariantId == variantId)
        .ExecuteUpdateAsync(set => set.SetProperty(s => s.QuantityOnHand, quantity)));

    private Task SkipWaiting() => api.Db(db => db.StockAlerts.ExecuteUpdateAsync(set => set
        .SetProperty(a => a.NextAttemptAt, DateTimeOffset.UtcNow.AddMinutes(-1))));
}

public class StockAlertBackgroundTests(StockAlertBackgroundTests.Api api) : IClassFixture<StockAlertBackgroundTests.Api>
{
    public class Api : OrderEmailBackgroundTests.Api
    {
        protected override Dictionary<string, string> Settings => new() { ["Email:StockAlertSeconds"] = "1" };
    }

    [Fact]
    public async Task Adding_stock_by_hand_sends_the_alert_by_itself()
    {
        var variant = await api.AddVariant();
        const string email = "zoe@example.com";
        await api.Browser().PostAsJsonAsync($"/api/variants/{variant.Id}/stock-alerts", new { email });

        var admin = api.Browser(await api.AddUser(UserRole.Admin));
        var answer = await admin.PostAsJsonAsync($"/api/variants/{variant.Id}/stock/adjustments", new { quantityChange = 5, type = "Adjustment" });
        Assert.Equal(HttpStatusCode.OK, answer.StatusCode);

        for (var i = 0; i < 150 && api.Resend.To(email).Count == 0; i++)
            await Task.Delay(100);

        Assert.Single(api.Resend.To(email));
    }
}
