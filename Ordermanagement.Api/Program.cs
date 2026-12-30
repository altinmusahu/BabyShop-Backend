using System.Text.Json.Serialization;
using BabyShop.Api.Controllers;
using BabyShop.CommonApi.Configuration;
using BabyShop.CommonApi.ExceptionHandler;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Enums are sent and received as text ("Pending") instead of numbers
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Adds the "Authorize" button: paste the AccessToken from /api/auth/login
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Access token from POST /api/auth/login"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var corsOrigins = builder.Configuration
    .GetSection("Cors:Origins")
    .Get<string[]>()
    ?? [
        "https://babyshop-frontend-production.up.railway.app",
        "https://babyshop-admin-panel-production.up.railway.app",
        "https://shop.babyin.ch",
        "http://localhost:5174",
        "http://localhost:5173"
    ];

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .WithOrigins(corsOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// A body that cannot be read is answered with ProblemDetails too (400), not with an empty response
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);

builder.Services.AddBabyShop(builder.Configuration);
builder.Services.AddBabyShopAuthentication(builder.Configuration);

var app = builder.Build();

// Railway terminates HTTPS in its proxy; trust its X-Forwarded-* headers so Request.Scheme is "https"
var forwardedHeaders = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
forwardedHeaders.KnownNetworks.Clear();
forwardedHeaders.KnownProxies.Clear();
app.UseForwardedHeaders(forwardedHeaders);

app.UseExceptionHandler();

app.UseCors();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthController();
app.MapUsersController();
app.MapCategoriesController();
app.MapBrandsController();
app.MapAgeRangesController();
app.MapProductsController();
app.MapStockController();
app.MapProductReviewsController();
app.MapSuppliersController();
app.MapPurchaseOrdersController();
app.MapCartsController();
app.MapGiftListsController();
app.MapOrdersController();
app.MapReturnsController();
app.MapVouchersController();
app.MapCouponsController();
app.MapPaymentsController();
app.MapShippingMethodsController();
app.MapShipmentsController();
app.MapFilesController();

app.LogMissingSettings();

app.Run();

// Lets the tests start the API
public partial class Program;
