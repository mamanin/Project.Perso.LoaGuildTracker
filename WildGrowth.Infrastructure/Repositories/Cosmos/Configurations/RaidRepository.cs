using Mapster;
using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Mappers.Configurations;
using WildGrowth.Application.Repositories.Cosmos.Configurations;
using WildGrowth.Application.Responses;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Domain.Entities.Configurations.Objects;
using WildGrowth.Domain.Entities.Configurations.Types;

namespace WildGrowth.Infrastructure.Repositories.Cosmos.Configurations;

public class RaidRepository : IRaidRepository
{
    private readonly DbSet<Raid> _raids;
    private readonly TypeAdapterConfig _config;
    private readonly IApplicationContext _context;

    public RaidRepository(IApplicationContext context, TypeAdapterConfig config)
    {
        _raids = context.Raids;
        _config = config;
        _context = context;
    }
    
    public async Task<Raid> GetAsync(string type, CancellationToken cancellationToken = default)
    {
        await Task.Delay(1, cancellationToken);
        throw new NotImplementedException();
    }

    public async Task<ConfigurationListResponse<RaidResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // var raidsEntity = await _raids
        //     .AsNoTracking()
        //     .Include(x => x.GatesPersistence)
        //     .ToListAsync(cancellationToken);
        //
        // var raidsMapped = raidsEntity.Adapt<List<RaidResponse>>();
        
        try { 
            var brut = await _raids
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);
            
            // var mapperly = await _raids
            //     .AsNoTracking()
            //     .Select(x => RaidMapperly.MapFromRaid(x))
            //     .FirstOrDefaultAsync(cancellationToken);
            
            // var mapsterToAdapt = await _raids
            //     .AsNoTracking()
            //     .FirstOrDefaultAsync(cancellationToken);
            //
            // var mapsterAdapt = mapsterToAdapt.Adapt<RaidResponse>();
            //
            // var mapster = await _raids
            //     .AsNoTracking()
            //     .ProjectToType<RaidResponse>(_config)
            //     .FirstOrDefaultAsync(cancellationToken);

            return new ConfigurationListResponse<RaidResponse>
            {
                Items = []
            };
        }
        catch (Exception e)
        {
            Console.WriteLine(e);

            return new ConfigurationListResponse<RaidResponse>
            {
                Items = []
            };
        }
    }
}