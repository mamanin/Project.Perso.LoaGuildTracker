using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WildGrowth.Infrastructure.Persistence.Internal;

namespace WildGrowth.Infrastructure.Persistence.Configurations;

public class BusinessEventLogConfiguration : IEntityTypeConfiguration<BusinessEventLog>
{
    public void Configure(EntityTypeBuilder<BusinessEventLog> builder)
    {
        builder
            .HasKey(l => l.EventId);

        builder
            .HasIndex(l => l.EventId);

        builder
            .HasIndex(l => l.TransactionId);
        
        builder
            .Property(e => e.TransactionId)
            .HasMaxLength(100);

        builder
            .Property(e => e.EventName)
            .HasMaxLength(100);
        
        builder
            .Property(e => e.Content)
            .HasMaxLength(1000);

        builder
            .Property(e => e.State)
            .HasConversion<string>();
    }
}