using Qaryati.API;
using Qaryati.API.Middleware;
using Qaryati.API.Security;
using Qaryati.Infrastructure;
using Qaryati.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("Qaryati")
    ?? throw new InvalidOperationException(
        "ConnectionStrings:Qaryati is required.");

builder.Services.AddControllers();

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddQaryatiPersistence(connectionString);

builder.Services.AddQaryatiIdentity(connectionString);

builder.Services.AddQaryatiAuthentication(
    builder.Configuration);

builder.Services.AddQaryatiServices();

var app = builder.Build();

app.UseExceptionHandler();

app.UseStatusCodePages();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

await AuthSeeder.SeedAsync(
    app.Services, app.Configuration);

app.Run();

public partial class Program
{
}
