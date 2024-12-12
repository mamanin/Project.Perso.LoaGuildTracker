using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Infrastructure.Persistence.EntityConfigurations.Configurations;

public class ClassConfiguration : IEntityTypeConfiguration<Class>
{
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
