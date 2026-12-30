using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Nodes;
using BabyShop.CommonApi.BackgroundServices;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Services;
using BabyShop.Infrastructure.Clients;
using BabyShop.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using Ordermanagement.Domain.Entities;

namespace BabyShop.Tests.Support;

/// <summary>
/// The whole API on its own database, with fake Payrexx and Resend. Nothing leaves this computer
/// </summary>
public class ShopApi : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string Shop = "https://babyin.shop";

    private string connectionString = null!;

    public FakePayrexx Payrexx { get; } = new();
    public FakeResend Resend { get; } = new();
    public ConcurrentQueue<string> Log { get; } = new();

    /// <summary>
    /// Settings of a derived setup, e.g. without Payrexx
    /// </summary>
    protected virtual Dictionary<string, string> Settings => [];

    /// <summary>
    /// Off by default: the tests send the e-mails themselves, at a known moment
    /// </summary>
    protected virtual bool RunsBackgroundService => false;

    public virtual async Task InitializeAsync()
    {
        connectionString = await TestDatabase.Create();

        await using var scope = Services.CreateAsyncScope();
        var host = new NpgsqlConnectionStringBuilder(scope.ServiceProvider.GetRequiredService<BabyShopDbContext>().Database.GetConnectionString()).Host;

        if (host is not ("localhost" or "127.0.0.1"))
            throw new InvalidOperationException($"The tests must only use a local database, not {host}.");
    }

    async Task IAsyncLifetime.DisposeAsync() => await base.DisposeAsync();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Not "Development": that would read the settings of a real database
        builder.UseEnvironment("Testing");

        var settings = new Dictionary<string, string>
        {
            ["ConnectionStrings:BabyShop"] = connectionString,
            ["Jwt:Key"] = "only-for-tests-only-for-tests-only-for-tests",
            ["Payrexx:Instance"] = $"https://{FakePayrexx.Instance}.payrexx.com/",
            ["Payrexx:ApiKey"] = FakePayrexx.ApiKey,
            ["Payrexx:StatusCacheSeconds"] = "0",
            ["Resend:ApiKey"] = FakeResend.ApiKey,
            ["Shop:AllowedReturnOrigins"] = Shop
        };

        foreach (var (key, value) in Settings)
            settings[key] = value;

        foreach (var (key, value) in settings)
            builder.UseSetting(key, value);

        builder.ConfigureLogging(logging => logging.ClearProviders().AddProvider(new QueueLogger(Log)));

        builder.ConfigureServices(services =>
        {
            services.AddHttpClient(nameof(IPayrexxClient)).ConfigurePrimaryHttpMessageHandler(() => Payrexx);
            services.AddHttpClient(nameof(IEmailSender)).ConfigurePrimaryHttpMessageHandler(() => Resend);

            if (!RunsBackgroundService)
                services.Remove(services.Single(s => s.ServiceType == typeof(IHostedService)
                    && s.ImplementationType == typeof(OrderEmailBackgroundService)));
        });
    }

    public async Task<T> Db<T>(Func<BabyShopDbContext, Task<T>> action)
    {
        await using var scope = Services.CreateAsyncScope();

        return await action(scope.ServiceProvider.GetRequiredService<BabyShopDbContext>());
    }

    public Task<Order> Load(Guid orderId) => Db(db => db.Orders.AsNoTracking().Include(o => o.Payments).SingleAsync(o => o.Id == orderId));

    public Task<List<OrderEmail>> Emails(Guid orderId)
        => Db(db => db.OrderEmails.AsNoTracking().Where(e => e.OrderId == orderId).OrderBy(e => e.Kind).ToListAsync());

    public Task<Order> AddOrder(Guid? userId = null, string language = "fr", Action<Order>? change = null) => Db(async db =>
    {
        var order = TestOrders.Create(userId, language);
        change?.Invoke(order);
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        return order;
    });

    public Task<User> AddUser(UserRole role = UserRole.Customer) => Db(async db =>
    {
        var user = User.Create($"{Guid.NewGuid():N}@example.com", null, "Test", "User", null, "fr", false);
        user.ChangeRole(role);
        db.Users.Add(user);
        await db.SaveChangesAsync();

        return user;
    });

    /// <summary>
    /// A product with one variant and its stock
    /// </summary>
    public Task<ProductVariant> AddVariant(int stock = 0, string name = "Body", string? size = "62", string? color = "Bleu") => Db(async db =>
    {
        var category = Category.Create(0, null);
        var brand = Brand.Create("Brand", $"{Guid.NewGuid():N}", null);
        db.AddRange(category, brand);
        await db.SaveChangesAsync();

        var product = Product.Create(category.Id, brand.Id, "Active", 8.1m, false, false, null);
        db.Add(product);
        await db.SaveChangesAsync();

        var variant = ProductVariant.Create(product.Id, $"{Guid.NewGuid():N}"[..13], null, size, color, 19.90m, null, 0);
        db.AddRange(variant, ProductTranslations.Create(product.Id, "fr", name, null, null, null),
            ProductTranslations.Create(product.Id, "de", $"{name} (de)", null, null, null));
        await db.SaveChangesAsync();
        db.Add(StockItems.Create(variant.Id, stock, 0, 0));
        await db.SaveChangesAsync();

        return variant;
    });

    public Task AddPayment(Payment payment) => Db(async db =>
    {
        db.Payments.Add(payment);

        return await db.SaveChangesAsync();
    });

    /// <summary>
    /// A browser, signed in like the storefront does it: with the access_token cookie
    /// </summary>
    public HttpClient Browser(User? user = null)
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), HandleCookies = false });

        if (user is not null)
            client.DefaultRequestHeaders.Add("Cookie", $"access_token={Services.GetRequiredService<ITokenService>().CreateToken(user).AccessToken}");

        return client;
    }

    public static string ReturnUrl(Guid orderId, string language = "fr") => $"{Shop}/{language}/commande/merci/{orderId}";

    public async Task<Answer> Pay(Guid orderId, string? method = "Twint", string? returnUrl = null, HttpClient? browser = null)
        => await Answer.Read(await (browser ?? Browser()).PostAsJsonAsync($"/api/orders/{orderId}/payment-session",
            new { method, voucherCode = (string?)null, returnUrl = returnUrl ?? ReturnUrl(orderId) }));

    public async Task<Answer> Status(Guid orderId, HttpClient? browser = null)
        => await Answer.Read(await (browser ?? Browser()).GetAsync($"/api/orders/{orderId}/payment-session"));

    public Task<Answer> Notify(Guid orderId) => Notify(new JsonObject
    {
        ["transaction"] = new JsonObject { ["status"] = "confirmed", ["referenceId"] = orderId.ToString() }
    }.ToJsonString());

    public async Task<Answer> Notify(string body, string contentType = "application/json", string? signature = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/payments/webhooks/payrexx") { Content = new StringContent(body, Encoding.UTF8) };
        request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);

        if (signature is not null)
            request.Headers.Add("X-Webhook-Signature", signature);

        return await Answer.Read(await Browser().SendAsync(request));
    }

    public async Task SendEmails()
    {
        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IOrderEmailService>().SendDueEmails(CancellationToken.None);
        await scope.ServiceProvider.GetRequiredService<IStockAlertService>().SendDueAlerts(CancellationToken.None);
    }

    /// <summary>
    /// Pretends the waiting time before the next try is over
    /// </summary>
    public Task SkipWaiting() => Db(db => db.OrderEmails.ExecuteUpdateAsync(set => set
        .SetProperty(e => e.NextAttemptAt, DateTimeOffset.UtcNow.AddMinutes(-1))));

    private sealed class QueueLogger(ConcurrentQueue<string> log) : ILoggerProvider, ILogger
    {
        public ILogger CreateLogger(string categoryName) => this;
        public void Dispose() { }
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => log.Enqueue($"{logLevel}: {formatter(state, exception)} {exception}");
    }
}

/// <param name="ContentType">Of the answer</param>
public record Answer(int Code, JsonNode? Body, string? ContentType)
{
    public string? Status => (string?)Body?["status"];
    public string? RedirectUrl => (string?)Body?["redirectUrl"];

    public static async Task<Answer> Read(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();

        return new Answer((int)response.StatusCode, text.Length > 0 ? JsonNode.Parse(text) : null, response.Content.Headers.ContentType?.MediaType);
    }
}
