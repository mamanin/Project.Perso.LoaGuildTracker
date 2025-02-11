using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Responses;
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

    public GuildRepository(IApplicationContext context)
    {
        _guilds = context.Guilds ?? throw new ArgumentNullException(nameof(context.Guilds));
    }

    /// <inheritdoc />
    public Task<GuildResponse?> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => _guilds
            .Where(x => x.Id == $"{DocumentType.GuildDocument}|{id}")
            .ProjectTo<GuildResponse>()
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<GuildResponse> CreateAsync(Guild guild, CancellationToken cancellationToken = default)
    {
        var result = await _guilds
            .AddAsync(guild, cancellationToken);

        return result.Entity
            .MapTo<GuildResponse>();
    }
}
