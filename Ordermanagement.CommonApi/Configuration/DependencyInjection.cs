using BabyShop.Application.Services;
using BabyShop.CommonApi.BackgroundServices;
using BabyShop.Domain.Settings;
using BabyShop.Domain.Utils.Repositories;
using BabyShop.Domain.Utils.Services;
using BabyShop.Infrastructure.Clients;
using BabyShop.Infrastructure.Data;
using BabyShop.Infrastructure.Data.Repository;
using BabyShop.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BabyShop.CommonApi.Configuration;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the DbContext, repositories and services. Everything that uses the DbContext is scoped (one instance per HTTP request)
    /// </summary>
    public static IServiceCollection AddBabyShop(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("BabyShop")
            ?? throw new InvalidOperationException("Connection string 'BabyShop' was not found.");

        services.AddDbContext<BabyShopDbContext>(options => options.UseNpgsql(connectionString));

        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        // "Sign in with Google": only the public client id is needed to check Google ID tokens
        services.Configure<GoogleSettings>(configuration.GetSection(GoogleSettings.SectionName));
        services.AddSingleton<IGoogleTokenValidator, GoogleTokenValidator>();

        // File storage: the "Storage" section wins, otherwise the AWS_* variables Railway adds for a connected bucket
        services.AddOptions<StorageSettings>()
            .Bind(configuration.GetSection(StorageSettings.SectionName))
            .PostConfigure(settings =>
            {
                string? OrEnvironment(string? value, string key) => string.IsNullOrWhiteSpace(value) ? configuration[key] : value;

                settings.ServiceUrl = OrEnvironment(settings.ServiceUrl, "AWS_ENDPOINT_URL");
                settings.Region = OrEnvironment(settings.Region, "AWS_DEFAULT_REGION");
                settings.BucketName = OrEnvironment(settings.BucketName, "AWS_S3_BUCKET_NAME");
                settings.AccessKeyId = OrEnvironment(settings.AccessKeyId, "AWS_ACCESS_KEY_ID");
                settings.SecretAccessKey = OrEnvironment(settings.SecretAccessKey, "AWS_SECRET_ACCESS_KEY");
            });
        services.AddSingleton<IFileStorage, S3FileStorage>();
        services.AddScoped<IFileService, FileService>();

        // Online payment and the e-mails of paid orders. Both stay off until their keys are set (see StartupWarnings)
        services.Configure<ShopSettings>(configuration.GetSection(ShopSettings.SectionName));
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        services.Configure<PayrexxSettings>(configuration.GetSection(PayrexxSettings.SectionName));
        services.Configure<ResendSettings>(configuration.GetSection(ResendSettings.SectionName));
        services.AddMemoryCache();

        services.AddHttpClient<IPayrexxClient, PayrexxClient>(client =>
            {
                client.BaseAddress = new Uri(PayrexxClient.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(8);
            })
            .RedactLoggedHeaders([PayrexxClient.ApiKeyHeader]);

        services.AddHttpClient<IEmailSender, ResendEmailSender>(client =>
            {
                client.BaseAddress = new Uri(ResendEmailSender.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(20);
            })
            .RedactLoggedHeaders(["Authorization"]);

        services.AddHostedService<OrderEmailBackgroundService>();

        // Repositories
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();
        services.AddScoped<IAgeRangeRepository, AgeRangeRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IStockRepository, StockRepository>();
        services.AddScoped<IProductReviewRepository, ProductReviewRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IGiftListRepository, GiftListRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IReturnRepository, ReturnRepository>();
        services.AddScoped<IVoucherRepository, VoucherRepository>();
        services.AddScoped<ICouponRepository, CouponRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IOrderEmailRepository, OrderEmailRepository>();
        services.AddScoped<IStockAlertRepository, StockAlertRepository>();
        services.AddScoped<IShippingMethodRepository, ShippingMethodRepository>();
        services.AddScoped<IShipmentRepository, ShipmentRepository>();

        // Services
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IBrandService, BrandService>();
        services.AddScoped<IAgeRangeService, AgeRangeService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IStockService, StockService>();
        services.AddScoped<IProductReviewService, ProductReviewService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IGiftListService, GiftListService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IReturnService, ReturnService>();
        services.AddScoped<IVoucherService, VoucherService>();
        services.AddScoped<ICouponService, CouponService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IPaymentSessionService, PaymentSessionService>();
        services.AddScoped<IOrderEmailService, OrderEmailService>();
        services.AddScoped<IStockAlertService, StockAlertService>();
        services.AddScoped<IShippingMethodService, ShippingMethodService>();
        services.AddScoped<IShipmentService, ShipmentService>();
        services.AddScoped<IAuthTokenService, AuthTokenService>();

        return services;
    }
}
