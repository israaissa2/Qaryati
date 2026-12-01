using Microsoft.EntityFrameworkCore;
using Qaryati.Domain.Entities;

namespace Qaryati.Infrastructure.Persistence;

public sealed class QaryatiDbContext : DbContext
{
    public QaryatiDbContext(
        DbContextOptions<QaryatiDbContext> options)
        : base(options)
    {
    }

    public DbSet<Village> Villages => Set<Village>();

    public DbSet<Governorate> Governorates => Set<Governorate>();

    public DbSet<Source> Sources => Set<Source>();

    public DbSet<VillageName> VillageNames => Set<VillageName>();

    public DbSet<PopulationRecord> PopulationRecords
        => Set<PopulationRecord>();

    public DbSet<KnowledgeEntry> KnowledgeEntries
        => Set<KnowledgeEntry>();

    public DbSet<NearbyPlace> NearbyPlaces => Set<NearbyPlace>();

    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("dbo");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(QaryatiDbContext).Assembly);
    }
}
