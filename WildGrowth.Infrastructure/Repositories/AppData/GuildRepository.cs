using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Infrastructure.Repositories.AppData;

/// <summary>
///     Repository for the <see cref="Guild"/> entity.
/// </summary>
public class GuildRepository : IGuildRepository
{
    private readonly DbSet<Guild> _guilds;

    public GuildRepository(IApplicationContext context)
    {
        _guilds = context.Guilds;
    }
    
    /// <inheritdoc />
    public async Task<GuildResponse> CreateAsync(Guild guild, CancellationToken cancellationToken)
    {
        var result = await _guilds
            .AddAsync(guild, cancellationToken);

        return result.Entity
            .MapTo<GuildResponse>();
    }
}
