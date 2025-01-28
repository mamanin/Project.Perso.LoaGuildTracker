using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WildGrowth.Domain.Domain.Entities.AppData;

namespace WildGrowth.Infrastructure.Persistence.EntityConfigurations.AppData;

/// <summary>
///     Configuration for the <see cref="Guild"/> entity.
/// </summary>
public class GuildConfiguration : IEntityTypeConfiguration<Guild>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Guild> builder)
    {
        builder
            .HasPartitionKey(e => e.DocumentId)
            .HasKey(e => e.Id);

        builder
            .Property(e => e.DocumentType)
            .HasConversion<string>();
    }
}
