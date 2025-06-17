using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Abstractions;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="GuildCharacterRelation"/> entity.
/// </summary>
public class GuildCharacterRelationRepository : BaseTableRepository, IGuildCharacterRelationRepository
{
    private readonly ITableSet<GuildCharacterRelation> _client;

    public GuildCharacterRelationRepository(ITableContext context)
    {
        _client = context.GuildCharacterRelations ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<GuildCharacterRelation?> GetAsync(Guid guildId, Guid characterId, CancellationToken cancellationToken = default)
        => await _client.GetAsync(guildId.ToString(), characterId.ToString(), cancellationToken);

    /// <inheritdoc />
    public async Task<GuildCharacterRelation[]> GetByGuildIdAsync(Guid guildId, CancellationToken cancellationToken = default)
        => await _client
            .QueryAsync(
                CreateQueryFilter(filter => filter.Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<GuildCharacterRelation[]> GetByCharacterIdAsync(Guid characterId, CancellationToken cancellationToken = default)
        => await _client
            .QueryAsync(
                CreateQueryFilter(filter => filter.Where(nameof(GuildCharacterRelation.RowKey), characterId.ToString())),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Dictionary<Guid, string>> GetDictionaryByUserIdAsync(Guid guildId, Guid userId, CancellationToken cancellationToken = default)
        => await _client
            .QueryAsync(
                CreateQueryFilter(filter => filter
                    .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
                    .And()
                    .Where(nameof(GuildCharacterRelation.UserId), userId.ToString(), typeof(Guid))),
                cancellationToken)
            .ToDictionaryAsync(
                x => x.CharacterId,
                x => x.CharacterName,
                cancellationToken
            );

    /// <inheritdoc />
    public void Create(GuildCharacterRelation userCharacter)
        => _client.Create(userCharacter);

    /// <inheritdoc />
    public void Remove(GuildCharacterRelation userCharacter)
        => _client.Remove(userCharacter);
}
