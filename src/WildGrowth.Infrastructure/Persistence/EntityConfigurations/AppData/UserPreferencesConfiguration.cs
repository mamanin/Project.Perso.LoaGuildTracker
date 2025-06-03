using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Persistence.EntityConfigurations.AppData;

/// <summary>
///     Configuration for the <see cref="UserPreferences" /> entity.
/// </summary>
public class UserPreferencesConfiguration : IEntityTypeConfiguration<UserPreferences>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<UserPreferences> builder)
    {
        builder
            .HasPartitionKey(e => e.DocumentId)
            .HasKey(e => e.Id);

        builder
            .Property(e => e.DocumentType)
            .HasConversion<string>();

        builder
            .OwnsMany(e => e.RaidsPreferences
            );

        builder
            .OwnsMany(
                e => e.CharactersPreferences,
                cpBuilder =>
                {
                    cpBuilder
                        .OwnsMany(
                            e => e.TrackerPreferences,
                            tpBuilder =>
                            {
                                tpBuilder
                                    .Property(e => e.Progress)
                                    .HasConversion<string>();

                                tpBuilder
                                    .Property(e => e.Mode)
                                    .HasConversion<string>();
                            });
                });
    }
}
