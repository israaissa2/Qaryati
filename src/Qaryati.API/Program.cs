using Qaryati.API.Caching;
using Qaryati.API.Startup;
using Qaryati.Infrastructure.Geocoding;
using Qaryati.API;
using Qaryati.API.Documentation;
using Qaryati.API.Middleware;
using Qaryati.API.Security;
using Qaryati.Infrastructure;
using Qaryati.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

if (Directory.Exists("/run/secrets"))
{
    builder.Configuration.AddKeyPerFile(
        directoryPath: "/run/secrets",
        optional: false);
}

var connectionString = builder.Configuration
    .GetConnectionString("Qaryati")
    ?? throw new InvalidOperationException(
        "ConnectionStrings:Qaryati is required.");

builder.Services.AddQaryatiOutputCache();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<VillageCacheInvalidationFilter>();
});

builder.Services.AddHealthChecks();

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddQaryatiPersistence(connectionString);

builder.Services.AddQaryatiIdentity(connectionString);

builder.Services.AddQaryatiAuthentication(
    builder.Configuration);

builder.Services.AddQaryatiServices();

builder.Services.AddQaryatiGeocoding(
    builder.Configuration.GetConnectionString("Redis"),
    builder.Configuration["Geocoding:BaseUrl"]);

builder.Services.AddQaryatiSwagger();

builder.Services.AddQaryatiApiSecurity(
    builder.Configuration);

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();

app.UseExceptionHandler();

app.UseStatusCodePages();

if (app.Environment.IsDevelopment() ||
    app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

app.UseCors("QaryatiCors");

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

app.UseOutputCache();

app.MapControllers();

app.MapHealthChecks("/health").AllowAnonymous();

if (app.Configuration.GetValue<bool>("Database:ApplyMigrations"))
{
    await DatabaseInitializer.InitializeAsync(app.Services);
}

await AuthSeeder.SeedAsync(
    app.Services, app.Configuration);

app.Run();

public partial class Program
{
}





