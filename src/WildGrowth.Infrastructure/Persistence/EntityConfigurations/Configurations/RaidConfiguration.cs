using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Infrastructure.Persistence.EntityConfigurations.Configurations;

/// <summary>
///     Configuration for the <see cref="Raid"/> entity.
/// </summary>
public class RaidConfiguration : IEntityTypeConfiguration<Raid>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Raid> builder)
    {
        builder
            .HasPartitionKey(e => e.Type)
            .HasKey(e => e.Id);

        builder
            .Property(e => e.DocumentType)
            .HasConversion<string>();

        builder
            .OwnsMany(e => e.GatesPersistence,
                kvBuilder =>
                {
                    kvBuilder
                        .Property(e => e.Key)
                        .HasConversion<string>();

                    kvBuilder
                        .OwnsMany(e => e.Value,
                            gateBuilder =>
                            {
                                gateBuilder
                                    .Property(e => e.ILvlMin)
                                    .HasMaxLength(10);
                            });
                });
    }
}
