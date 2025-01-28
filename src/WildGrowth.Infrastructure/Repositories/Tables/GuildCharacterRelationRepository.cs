using Microsoft.Extensions.Options;
using WildGrowth.Application.Persistence;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Domain.Entities.Tables;
using WildGrowth.Infrastructure.Options;
using WildGrowth.Infrastructure.Repositories.Tables.Abstractions;
using WildGrowth.Infrastructure.Repositories.Tables.Clients;

namespace WildGrowth.Infrastructure.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="GuildCharacterRelation"/> entity.
/// </summary>
public class GuildCharacterRelationRepository : TableStorageRepository<GuildCharacterRelation>, IGuildCharacterRelationRepository
{
    public GuildCharacterRelationRepository(ITableContext context, NotifyingTableServiceClient serviceClient, IOptions<TableStorageOptions> options)
        : base(context, serviceClient, options.Value.GuildCharacterTableName) { }

    /// <inheritdoc />
    public async Task<GuildCharacterRelation[]> GetByGuildIdAsync(Guid guildId, CancellationToken cancellationToken = default)
        => await GetByPartitionKeyAsync(guildId.ToString(), cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<GuildCharacterRelation[]> GetByCharacterIdAsync(Guid characterId, CancellationToken cancellationToken = default)
        => await GetByRowKeyAsync(characterId.ToString(), cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Dictionary<Guid, string>> GetDictionaryByUserIdAsync(Guid guildId, Guid userId, CancellationToken cancellationToken = default)
    {
        var result = await _client
            .QueryAsync<GuildCharacterRelation>(
                x =>
                    x.PartitionKey == guildId.ToString()
                    && x.UserId == userId,
                cancellationToken: cancellationToken)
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
    public Task RemoveAsync(Guid guildId, Guid characterId, CancellationToken cancellationToken = default)
        => base.RemoveAsync(guildId.ToString(), characterId.ToString(), cancellationToken);
}
