var builder = WebApplication.CreateBuilder(args);

// Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger UI for local development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Temporary endpoint to verify Swagger works
app.MapGet("/api/health", () => Results.Ok(new
{
    status = "Healthy",
    service = "Ordermanagement.Api"
}))
.WithName("GetHealth")
.WithTags("Health");

app.Run();
