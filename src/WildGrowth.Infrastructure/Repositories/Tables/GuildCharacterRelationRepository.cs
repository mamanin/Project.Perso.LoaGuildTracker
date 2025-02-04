using Microsoft.Extensions.Options;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Options;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Abstractions;
using WildGrowth.Repositories.Tables.Clients;
using WildGrowth.Repositories.Tables.Extensions;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="GuildCharacterRelation"/> entity.
/// </summary>
public class GuildCharacterRelationRepository : TableStorageRepository<GuildCharacterRelation>, IGuildCharacterRelationRepository
{
    public GuildCharacterRelationRepository(ITableContext context, NotifyingTableServiceClient serviceClient, IOptions<TableStorageOptions> options)
        : base(context, serviceClient, options.Value.GuildCharacterTableName) { }

    /// <inheritdoc />
    public async Task<GuildCharacterRelation?> GetAsync(Guid guildId, Guid characterId, CancellationToken cancellationToken = default)
        => await base.GetAsync(guildId.ToString(), characterId.ToString(), cancellationToken);

    /// <inheritdoc />
    public async Task<GuildCharacterRelation[]> GetByGuildIdAsync(Guid guildId, CancellationToken cancellationToken = default)
        => await QueryAsync(
                TableQueryFilterExtensions.TableQueryFilter
                    .WithPartitionKey(guildId.ToString()),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<GuildCharacterRelation[]> GetByCharacterIdAsync(Guid characterId, CancellationToken cancellationToken = default)
        => await QueryAsync(
                TableQueryFilterExtensions.TableQueryFilter
                    .WithRowKey(characterId.ToString()),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Dictionary<Guid, string>> GetDictionaryByUserIdAsync(Guid guildId, Guid userId, CancellationToken cancellationToken = default)
    {
        var result = await QueryAsync(
                TableQueryFilterExtensions
                    .TableQueryFilter
                    .WithPartitionKey(guildId.ToString())
                    .And()
                    .WithProperty(nameof(GuildCharacterRelation.UserId), typeof(Guid), userId.ToString()),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

        return result.ToDictionary(
            x => x.CharacterId,
            x => x.CharacterName
        );
    }

    /// <inheritdoc />
    public new Task CreateAsync(GuildCharacterRelation userCharacter, CancellationToken cancellationToken = default)
        => base.CreateAsync(userCharacter, cancellationToken);

    /// <inheritdoc />
    public new Task RemoveAsync(GuildCharacterRelation userCharacter, CancellationToken cancellationToken = default)
        => base.RemoveAsync(userCharacter, cancellationToken);
}
