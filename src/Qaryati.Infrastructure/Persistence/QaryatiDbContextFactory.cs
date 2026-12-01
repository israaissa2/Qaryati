using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Qaryati.Infrastructure.Persistence;

public sealed class QaryatiDbContextFactory
    : IDesignTimeDbContextFactory<QaryatiDbContext>
{
    public QaryatiDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable(
                "QARYATI_CONNECTION_STRING")
            ?? "Server=localhost,1433;Database=Qaryati;Integrated Security=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<QaryatiDbContext>();

        options.UseSqlServer(connectionString);

        return new QaryatiDbContext(options.Options);
    }
}
