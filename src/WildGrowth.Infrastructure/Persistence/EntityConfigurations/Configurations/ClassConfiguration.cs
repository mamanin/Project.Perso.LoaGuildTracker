using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WildGrowth.Domain.Domain.Entities.Configurations;

namespace WildGrowth.Infrastructure.Persistence.EntityConfigurations.Configurations;

/// <summary>
///     Configuration for the <see cref="Class"/> entity.
/// </summary>
public class ClassConfiguration : IEntityTypeConfiguration<Class>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Class> builder)
    {
        builder
            .HasPartitionKey(e => e.Type)
            .HasKey(e => e.Id);

        builder
            .Property(e => e.DocumentType)
            .HasConversion<string>();

        builder
            .Property(e => e.Group)
            .HasConversion<string>();

        builder
            .Property(e => e.Role)
            .HasConversion<string>();

        builder
            .OwnsMany(e => e.Links);
    }
}
