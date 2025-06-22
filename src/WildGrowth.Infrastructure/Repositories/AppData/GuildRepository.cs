using Microsoft.EntityFrameworkCore;
using WildGrowth.Core.Mapper;
using WildGrowth.Core.Mapper.Extensions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Extensions;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.AppData;

/// <summary>
///     Repository for the <see cref="Guild"/> entity.
/// </summary>
public class GuildRepository : IGuildRepository
{
    private readonly DbSet<Guild> _guilds;
    private readonly IMapperProvider _mapperProvider;

    public GuildRepository(IApplicationContext context, IMapperProvider mapperProvider)
    {
        _guilds = context.Guilds ?? throw new ArgumentNullException(nameof(context));
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
    }

    /// <inheritdoc />
    public async Task<Guild?> GetEntityAsync(Guid id, CancellationToken cancellationToken = default)
        => await _guilds
            .FindAsync([$"{DocumentType.GuildDocument}|{id}"], cancellationToken);

    /// <inheritdoc />
    public Task<T?> GetAsync<T>(Guid id, CancellationToken cancellationToken = default)
        => _guilds
            .Where(x => x.Id == $"{DocumentType.GuildDocument}|{id}")
            .ProjectTo<T>(_mapperProvider)
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Guild> CreateAsync(Guild guild, CancellationToken cancellationToken = default)
    {
        var result = await _guilds
            .AddAsync(guild, cancellationToken);

        return result.Entity;
    }
}
