using Microsoft.EntityFrameworkCore;
using Qaryati.Infrastructure.Identity;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.API.Startup;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var database = scope.ServiceProvider
            .GetRequiredService<QaryatiDbContext>();

        var authDatabase = scope.ServiceProvider
            .GetRequiredService<AuthDbContext>();

        await database.Database.MigrateAsync();

        await authDatabase.Database.MigrateAsync();
    }
}
