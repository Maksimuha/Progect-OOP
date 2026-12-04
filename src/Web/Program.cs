using infostructure;
using Scalar.AspNetCore;

string SettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
bool isfileExists = File.Exists(SettingsPath);

var builder = WebApplication.CreateBuilder(args);

var configurationFilePath = builder.Configuration.AddJsonFile(SettingsPath).Build();

var BDConfig = new infostructure.BDConfig();

configurationFilePath.GetSection("BDConfig").Bind(BDConfig);

builder.Services.AddOpenApi();
builder.Services.AddSingleton(BDConfig);
builder.Services.AddControllers();

var app = builder.Build();

var config = app.Services.GetRequiredService<BDConfig>();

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

