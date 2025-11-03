using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="EntityDiscordRelation"/> entity.
/// </summary>
public class EntityDiscordRelationRepository : IEntityDiscordRelationRepository
{
    private readonly ITableSet<EntityDiscordRelation> _entityDiscordRelations;

    public EntityDiscordRelationRepository(ITableContext context)
    {
        _entityDiscordRelations = context.EntityDiscordRelations ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<EntityDiscordRelation?> GetAsync(string entityType, string discordKey, CancellationToken cancellationToken = default)
        => await _entityDiscordRelations
            .FindAsync(entityType, discordKey, cancellationToken);

    /// <inheritdoc />
    public void Create(EntityDiscordRelation entityDiscord)
        => _entityDiscordRelations.Create(entityDiscord);

    /// <inheritdoc />
    public void Remove(EntityDiscordRelation entityDiscord)
        => _entityDiscordRelations.Remove(entityDiscord);
}
