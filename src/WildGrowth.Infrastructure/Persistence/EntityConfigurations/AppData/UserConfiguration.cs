using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Persistence.EntityConfigurations.AppData;

/// <summary>
///     Configuration for the <see cref="User"/> entity.
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder
            .HasPartitionKey(e => e.DocumentId)
            .HasKey(e => e.Id);

        builder
            .Property(e => e.DocumentType)
            .HasConversion<string>();

        builder
            .OwnsOne(
                e => e.Preferences,
                prefBuilder =>
                {
                    prefBuilder
                        .OwnsMany(
                            x => x.RaidPreferences,
                            raidPrefBuilder =>
                            {
                                raidPrefBuilder
                                    .Property(e => e.RaidType)
                                    .HasMaxLength(15);
                            }
                        );
                }
            );
    }
}
