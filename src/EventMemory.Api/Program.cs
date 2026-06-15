using System.Text.Json.Serialization;
using EventMemory.Application.Events;
using EventMemory.Application.Uploads;
using EventMemory.Application.Wishes;
using EventMemory.Infrastructure;
using EventMemory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var platformPort = Environment.GetEnvironmentVariable("PORT");
var aspNetCoreUrls = Environment.GetEnvironmentVariable("ASPNETCORE_URLS");
if (!string.IsNullOrWhiteSpace(platformPort) &&
    (string.IsNullOrWhiteSpace(aspNetCoreUrls) ||
     aspNetCoreUrls.Contains("${PORT}", StringComparison.OrdinalIgnoreCase) ||
     aspNetCoreUrls.Contains("$PORT", StringComparison.OrdinalIgnoreCase)))
{
    var urls = string.IsNullOrWhiteSpace(aspNetCoreUrls)
        ? $"http://0.0.0.0:{platformPort}"
        : aspNetCoreUrls
            .Replace("${PORT}", platformPort, StringComparison.OrdinalIgnoreCase)
            .Replace("$PORT", platformPort, StringComparison.OrdinalIgnoreCase);

    Environment.SetEnvironmentVariable("ASPNETCORE_URLS", urls);
}

var builder = WebApplication.CreateBuilder(args);

var allowedOrigins = ReadAllowedOrigins(builder.Configuration);
builder.Services.AddCors(options =>
{
    options.AddPolicy("Web", policy =>
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<EventService>();
builder.Services.AddScoped<UploadService>();
builder.Services.AddScoped<WishService>();

var webRoot = builder.Environment.WebRootPath ?? Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
var configuredStorageRoot = builder.Configuration["Storage:Local:RootPath"];
if (string.IsNullOrWhiteSpace(configuredStorageRoot) || string.Equals(configuredStorageRoot, "wwwroot/uploads", StringComparison.OrdinalIgnoreCase))
{
    builder.Configuration["Storage:Local:RootPath"] = Path.Combine(webRoot, "uploads");
}

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Web");
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapGet("/api/health", () => Results.Ok(new
{
    status = "ok",
    service = "EventMemory.Api",
    utc = DateTimeOffset.UtcNow
}));
app.MapControllers();

if (!string.Equals(builder.Configuration["Database:SkipMigrations"], "true", StringComparison.OrdinalIgnoreCase))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<EventMemoryDbContext>();
    await db.Database.MigrateAsync();
    await DemoSeeder.SeedAsync(db);
}

app.Run();

static string[] ReadAllowedOrigins(IConfiguration configuration)
{
    var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    var csv = configuration["Cors:AllowedOriginsCsv"];
    if (!string.IsNullOrWhiteSpace(csv))
    {
        origins = origins
            .Concat(csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .ToArray();
    }

    return origins.Length > 0
        ? origins.Distinct(StringComparer.OrdinalIgnoreCase).ToArray()
        : ["http://localhost:3000", "http://localhost:3001"];
}
