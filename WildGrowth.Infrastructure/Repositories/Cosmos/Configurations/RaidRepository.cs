using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Repositories.Cosmos.Configurations;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Infrastructure.Repositories.Cosmos.Configurations;

public class RaidRepository : IRaidRepository
{
    private readonly DbSet<Raid> _raids;
    
    public RaidRepository(IApplicationContext context)
    {
        _raids = context.Raids;
    }
    
    public async Task<Raid> GetAsync(string type, CancellationToken cancellationToken = default)
    {
        await Task.Delay(1, cancellationToken);
        throw new NotImplementedException();
    }
}