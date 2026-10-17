using System.Text.Json.Serialization;
using BabyShop.Api.Controllers;
using BabyShop.CommonApi.Configuration;
using BabyShop.CommonApi.ExceptionHandler;

var builder = WebApplication.CreateBuilder(args);

// Enums are sent and received as text ("Pending") instead of numbers
builder.Services
    .AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddBabyShop(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapAgeRangesCrontroller();

app.MapControllers();

app.Run();
