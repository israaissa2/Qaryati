using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qaryati.Domain.Entities;

namespace Qaryati.Infrastructure.Persistence.Configurations;

public sealed class GovernorateConfiguration
    : IEntityTypeConfiguration<Governorate>
{
    public void Configure(EntityTypeBuilder<Governorate> builder)
    {
        ConfigurationRules.ConfigureEntity(
            builder, "Governorates");

        builder.Property(x => x.NameAr)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.NameEn)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(x => x.NameAr).IsUnique();
        builder.HasIndex(x => x.NameEn).IsUnique();
    }
}

public sealed class SourceConfiguration
    : IEntityTypeConfiguration<Source>
{
    public void Configure(EntityTypeBuilder<Source> builder)
    {
        ConfigurationRules.ConfigureEntity(
            builder, "Sources");

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Publisher)
            .HasMaxLength(200);

        builder.Property(x => x.Url)
            .HasMaxLength(2048);

        builder.Property(x => x.ReferenceDetails)
            .HasMaxLength(4000);

        builder.Property(x => x.PublishedDate)
            .HasColumnType("date");
    }
}

public sealed class VillageConfiguration
    : IEntityTypeConfiguration<Village>
{
    public void Configure(EntityTypeBuilder<Village> builder)
    {
        ConfigurationRules.ConfigureEntity(
            builder, "Villages");

        builder.Property(x => x.NameAr)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.NameEn)
            .HasMaxLength(200);

        builder.Property(x => x.NameOrigin)
            .HasMaxLength(4000);

        builder.Property(x => x.Municipality)
            .HasMaxLength(200);

        builder.Property(x => x.LocationDescription)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(x => x.Latitude)
            .HasPrecision(9, 6);

        builder.Property(x => x.Longitude)
            .HasPrecision(9, 6);

        builder.Property(x => x.ElevationMeters)
            .HasPrecision(12, 2);

        builder.Property(x => x.LandAreaKm2)
            .HasPrecision(12, 3);

        builder.HasOne<Governorate>()
            .WithMany()
            .HasForeignKey(x => x.GovernorateId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Source>()
            .WithMany()
            .HasForeignKey(x => x.NameOriginSourceId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(x => x.NameAr);

        builder.HasIndex(x => x.NameEn);

        builder.HasIndex(x => new
        {
            x.GovernorateId,
            x.NameAr
        });

        builder.ToTable("Villages", table =>
        {
            table.HasCheckConstraint(
                "CK_Villages_Latitude",
                "[Latitude] BETWEEN -90 AND 90");

            table.HasCheckConstraint(
                "CK_Villages_Longitude",
                "[Longitude] BETWEEN -180 AND 180");

            table.HasCheckConstraint(
                "CK_Villages_LandArea",
                "[LandAreaKm2] IS NULL OR [LandAreaKm2] >= 0");
        });
    }
}
