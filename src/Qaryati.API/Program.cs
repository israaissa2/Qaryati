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

builder.Services.AddQaryatiPersistence(connectionString);

builder.Services.AddQaryatiIdentity(connectionString);

builder.Services.AddQaryatiAuthentication(
    builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

await AuthSeeder.SeedAsync(app.Services, app.Configuration);

app.Run();

public partial class Program
{
}

