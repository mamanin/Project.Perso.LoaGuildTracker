using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Infrastructure.Persistence.EntityConfigurations.Configurations;

public class RaidConfiguration : IEntityTypeConfiguration<Raid>
{
    public void Configure(EntityTypeBuilder<Raid> builder)
    {
        builder
            .HasPartitionKey(e => e.Type)
            .HasKey(e => e.Id);
        
        builder
            .Property(e => e.DocumentType)
            .HasConversion<string>();

        builder
            .Ignore(e => e.Gates);
        
        builder
            .OwnsMany(e => e.GatesPersistence, kv =>
            {
                kv
                    .Property(e => e.Key)
                    .HasConversion<string>();
                
                kv
                    .OwnsMany(e => e.Values, gate =>
                    {
                        gate
                            .Property(e => e.ILvlMin)
                            .HasMaxLength(10);
                    });
            });
    }
}