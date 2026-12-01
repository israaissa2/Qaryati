using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Qaryati.Infrastructure.Identity;

public sealed class AuthDbContextFactory
    : IDesignTimeDbContextFactory<AuthDbContext>
{
    public AuthDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable(
                "QARYATI_CONNECTION_STRING")
            ?? "Server=localhost,1433;Database=Qaryati;Integrated Security=True;TrustServerCertificate=True";

        var options =
            new DbContextOptionsBuilder<AuthDbContext>();

        options.UseSqlServer(
            connectionString,
            sql => sql.MigrationsHistoryTable(
                "__AuthMigrationsHistory", "dbo"));

        return new AuthDbContext(options.Options);
    }
}
