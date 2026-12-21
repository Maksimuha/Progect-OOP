using infostructure;
using Npgsql;
using Scalar.AspNetCore;

string SettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
bool isfileExists = File.Exists(SettingsPath);

var builder = WebApplication.CreateBuilder(args);

// При локальном запуске Web находится в src/Web, а .env — рядом с Docker_compose.yml.
var projectRoot = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", ".."));
var envPath = Path.Combine(projectRoot, ".env");
IConfiguration? localVariables = null;
if (File.Exists(Path.Combine(projectRoot, "Docker_compose.yml")) && File.Exists(envPath))
{
    using var file = File.OpenRead(envPath);
    localVariables = new ConfigurationBuilder().AddIniStream(file).Build();
}

var configurationFilePath = builder.Configuration.AddJsonFile(SettingsPath).Build();

var BDConfig = new infostructure.BDConfig();

configurationFilePath.GetSection("BDConfig").Bind(BDConfig);

var connectionStringBuilder = new NpgsqlConnectionStringBuilder(BDConfig.ConnectionString)
{
    Database = GetRequiredVariable("POSTGRES_DB"),
    Username = GetRequiredVariable("POSTGRES_USER"),
    Password = GetRequiredVariable("POSTGRES_PASSWORD")
};
BDConfig.ConnectionString = connectionStringBuilder.ConnectionString;

builder.Services.AddOpenApi();
builder.Services.AddSingleton(BDConfig);
builder.Services.AddScoped<ApplicationDbContext>();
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

string GetRequiredVariable(string name)
{
    var value = Environment.GetEnvironmentVariable(name) ?? localVariables?[name];
    if (string.IsNullOrWhiteSpace(value))
        throw new InvalidOperationException($"Не задана переменная окружения {name}.");

    return value;
}

