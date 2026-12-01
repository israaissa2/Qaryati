using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qaryati.Domain.Common;
using Qaryati.Domain.Entities;

namespace Qaryati.Infrastructure.Persistence.Configurations;

internal static class ConfigurationRules
{
    public static void ConfigureEntity<T>(
        EntityTypeBuilder<T> builder,
        string tableName)
        where T : Entity
    {
        builder.HasBaseType((Type?)null);

        builder.ToTable(tableName);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Version)
            .IsRequired()
            .IsConcurrencyToken()
            .ValueGeneratedNever();
    }

    public static void ConfigureRecord<T>(
        EntityTypeBuilder<T> builder,
        string tableName,
        bool sourceRequired = false)
        where T : VillageRecord
    {
        ConfigureEntity(builder, tableName);

        builder.Property(x => x.ReviewedBy)
            .HasMaxLength(450);

        builder.Property(x => x.ReviewNote)
            .HasMaxLength(2000);

        builder.HasOne<Village>()
            .WithMany()
            .HasForeignKey(x => x.VillageId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Source>()
            .WithMany()
            .HasForeignKey(x => x.SourceId)
            .IsRequired(sourceRequired)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(x => new
        {
            x.VillageId,
            x.Status
        });
    }
}
