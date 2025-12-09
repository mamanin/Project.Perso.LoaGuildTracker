using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Core.TableSet.Extensions;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="GuildCharacterRelation"/> entity.
/// </summary>
public class GuildCharacterRelationRepository : IGuildCharacterRelationRepository
{
    private readonly ITableSet<GuildCharacterRelation> _guildCharacterRelations;

    public GuildCharacterRelationRepository(ITableContext context)
    {
        _guildCharacterRelations = context.GuildCharacterRelations ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<GuildCharacterRelation?> GetAsync(Guid guildId, Guid characterId, CancellationToken cancellationToken = default)
        => await _guildCharacterRelations
            .FindAsync(guildId.ToString(), characterId.ToString(), cancellationToken);

    /// <inheritdoc />
    public async Task<GuildCharacterRelation[]> ListByGuildIdAsync(Guid guildId, CancellationToken cancellationToken = default)
        => await _guildCharacterRelations
            .AsQueryable()
            .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<GuildCharacterRelation[]> ListByCharacterIdAsync(Guid characterId, CancellationToken cancellationToken = default)
        => await _guildCharacterRelations
            .AsQueryable()
            .Where(nameof(GuildCharacterRelation.RowKey), characterId.ToString())
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Dictionary<Guid, string>> ListByUserIdAsync(Guid guildId, Guid userId, CancellationToken cancellationToken = default)
        => await _guildCharacterRelations
            .AsQueryable()
            .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
            .Where(nameof(GuildCharacterRelation.UserId), userId.ToString(), type: typeof(Guid))
            .ToDictionaryAsync(
                x => x.CharacterId,
                x => x.CharacterName,
                cancellationToken: cancellationToken
            );

    /// <inheritdoc />
    public void Create(GuildCharacterRelation guildCharacter)
        => _guildCharacterRelations.Create(guildCharacter);

    /// <inheritdoc />
    public void Remove(GuildCharacterRelation guildCharacter)
        => _guildCharacterRelations.Remove(guildCharacter);
}
