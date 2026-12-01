using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qaryati.Domain.Entities;

namespace Qaryati.Infrastructure.Persistence.Configurations;

public sealed class VillageNameConfiguration
    : IEntityTypeConfiguration<VillageName>
{
    public void Configure(EntityTypeBuilder<VillageName> builder)
    {
        ConfigurationRules.ConfigureRecord(
            builder, "VillageNames");

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Language)
            .HasMaxLength(50);

        builder.HasIndex(x => x.Name);
    }
}

public sealed class PopulationRecordConfiguration
    : IEntityTypeConfiguration<PopulationRecord>
{
    public void Configure(
        EntityTypeBuilder<PopulationRecord> builder)
    {
        ConfigurationRules.ConfigureRecord(
            builder, "PopulationRecords", sourceRequired: true);

        builder.Property(x => x.Notes)
            .HasMaxLength(2000);

        builder.HasIndex(x => new
        {
            x.VillageId,
            x.Year,
            x.SourceId
        }).IsUnique();

        builder.ToTable("PopulationRecords", table =>
        {
            table.HasCheckConstraint(
                "CK_Population_Year",
                "[Year] >= 1");

            table.HasCheckConstraint(
                "CK_Population_Value",
                "[Population] >= 0");
        });
    }
}

public sealed class KnowledgeEntryConfiguration
    : IEntityTypeConfiguration<KnowledgeEntry>
{
    public void Configure(
        EntityTypeBuilder<KnowledgeEntry> builder)
    {
        ConfigurationRules.ConfigureRecord(
            builder, "KnowledgeEntries");

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(8000);

        builder.Property(x => x.Category)
            .HasMaxLength(100);

        builder.Property(x => x.Latitude)
            .HasPrecision(9, 6);

        builder.Property(x => x.Longitude)
            .HasPrecision(9, 6);

        builder.HasIndex(x => new
        {
            x.VillageId,
            x.Kind
        });

        builder.ToTable("KnowledgeEntries", table =>
        {
            table.HasCheckConstraint(
                "CK_Knowledge_Coordinates",
                @"([Latitude] IS NULL AND [Longitude] IS NULL)
                OR
                ([Latitude] IS NOT NULL
                 AND [Longitude] IS NOT NULL
                 AND [Latitude] BETWEEN -90 AND 90
                 AND [Longitude] BETWEEN -180 AND 180)");
        });
    }
}

public sealed class NearbyPlaceConfiguration
    : IEntityTypeConfiguration<NearbyPlace>
{
    public void Configure(
        EntityTypeBuilder<NearbyPlace> builder)
    {
        ConfigurationRules.ConfigureRecord(
            builder, "NearbyPlaces");

        builder.Property(x => x.PlaceName)
            .HasMaxLength(200);

        builder.Property(x => x.Relationship)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.DistanceKm)
            .HasPrecision(12, 3);

        builder.HasOne<Village>()
            .WithMany()
            .HasForeignKey(x => x.RelatedVillageId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.ToTable("NearbyPlaces", table =>
        {
            table.HasCheckConstraint(
                "CK_NearbyPlaces_Distance",
                "[DistanceKm] IS NULL OR [DistanceKm] >= 0");

            table.HasCheckConstraint(
                "CK_NearbyPlaces_NotSelf",
                "[RelatedVillageId] IS NULL OR [RelatedVillageId] <> [VillageId]");
        });
    }
}

public sealed class AuditEntryConfiguration
    : IEntityTypeConfiguration<AuditEntry>
{
    public void Configure(
        EntityTypeBuilder<AuditEntry> builder)
    {
        builder.ToTable("AuditEntries");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.ActorId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(x => x.EntityType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Action)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => new
        {
            x.EntityType,
            x.EntityId,
            x.At
        });
    }
}
