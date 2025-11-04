using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Core.TableSet.Extensions;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="GuildEventRelation"/> entity.
/// </summary>
public class GuildEventRelationRepository : IGuildEventRelationRepository
{
    private readonly ITableSet<GuildEventRelation> _guildEventRelations;

    public GuildEventRelationRepository(ITableContext context)
    {
        _guildEventRelations = context.GuildEventRelations ?? throw new ArgumentNullException(nameof(context));
    }
    
    /// <inheritdoc />
    public async Task<GuildEventRelation[]> ListByGuildIdAsync(Guid guildId, CancellationToken cancellationToken = default)
        => await _guildEventRelations
            .AsQueryable()
            .Where(nameof(GuildEventRelation.PartitionKey), guildId.ToString())
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public void Create(GuildEventRelation guildEvent)
        => _guildEventRelations.Create(guildEvent);
}
