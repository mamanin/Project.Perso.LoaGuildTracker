using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Mappers.Configurations;
using WildGrowth.Application.Repositories.Cosmos.Configurations;
using WildGrowth.Application.Responses;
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

    public async Task<ConfigurationListResponse<RaidResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var raidsEntity = await _raids
            .AsNoTracking()
            .Select(x => RaidMapperTest.MapFromRaid(x))
            .ToListAsync(cancellationToken);
        //  .ProjectTo<RaidResponse>(RaidMapperly.MapFromRaid)
        //  .ToConfigurationListResponseAsync(cancellationToken);
        

        return new ConfigurationListResponse<RaidResponse>
        {
            Items = raidsEntity
        };
    }
}