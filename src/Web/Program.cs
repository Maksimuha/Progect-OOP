using infostructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var config = builder.Configuration
    .GetRequiredSection("BDConfig")
    .Get<BDConfig>()
    ?? throw new InvalidOperationException("Не найдена конфигурация БД.");

builder.Services.AddOpenApi();
builder.Services.AddSingleton(config);
builder.Services.AddScoped<ApplicationDbContext>();
builder.Services.AddControllers();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    timestamp = DateTimeOffset.UtcNow
}));

app.MapControllers();
if (!app.Environment.IsProduction())
{
    app.MapOpenApi();              // /openapi/v1.json
    app.MapScalarApiReference();   // /scalar/v1
}
app.Run();
