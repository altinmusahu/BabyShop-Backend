using System.Text.Json.Serialization;
using BabyShop.Api.Controllers;
using BabyShop.CommonApi.Configuration;
using BabyShop.CommonApi.ExceptionHandler;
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
        "http://localhost:5173"
    ];

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .WithOrigins(
                "https://babyshop-frontend-production.up.railway.app",
                "http://localhost:5173",
                "http://localhost:5174")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddBabyShop(builder.Configuration);
builder.Services.AddBabyShopAuthentication(builder.Configuration);

var app = builder.Build();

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

app.Run();
