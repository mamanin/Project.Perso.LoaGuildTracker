using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WildGrowth.Domain.Entities;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Infrastructure.Persistence.Configurations;

public class RaidConfiguration : IEntityTypeConfiguration<RaidEntity>
{
    public void Configure(EntityTypeBuilder<RaidEntity> builder)
    {
        throw new NotImplementedException();
    }
}