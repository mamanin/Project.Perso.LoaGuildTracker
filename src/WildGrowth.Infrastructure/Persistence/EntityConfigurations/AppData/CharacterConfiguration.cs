using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WildGrowth.Domain.Domain.Entities.AppData;

namespace WildGrowth.Infrastructure.Persistence.EntityConfigurations.AppData;

/// <summary>
///     Configuration for the <see cref="Character"/> entity.
/// </summary>
public class CharacterConfiguration : IEntityTypeConfiguration<Character>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Character> builder)
    {
        builder
            .HasPartitionKey(e => e.DocumentId)
            .HasKey(e => e.Id);

        builder
            .Property(e => e.DocumentType)
            .HasConversion<string>();

        builder
            .OwnsMany(e => e.Tracker,
                trBuilder =>
                {
                    trBuilder
                        .Property(e => e.RaidType)
                        .HasMaxLength(10);
                    
                    trBuilder
                        .Property(e => e.Mode)
                        .HasConversion<string>();
                    
                    trBuilder
                        .Property(e => e.Progress)
                        .HasConversion<string>();
                });
    }
}
