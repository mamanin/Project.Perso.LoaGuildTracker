using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Abstractions;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="UserGuildRelation"/> entity.
/// </summary>
public class UserGuildRelationRepository : BaseTableRepository, IUserGuildRelationRepository
{
    private readonly ITableSet<UserGuildRelation> _client;

    public UserGuildRelationRepository(ITableContext context)
    {
        _client = context.UserGuildRelations ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<UserGuildRelation[]> GetByGuildAsync(Guid guildId, CancellationToken cancellationToken = default)
        => await _client
            .QueryAsync(
                CreateQueryFilter(filter => filter.Where(nameof(UserGuildRelation.RowKey), guildId.ToString())),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Dictionary<Guid, string>> GetDictionaryByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _client
            .QueryAsync(
                CreateQueryFilter(filter => filter.Where(nameof(UserGuildRelation.PartitionKey), userId.ToString())),
                cancellationToken)
            .ToDictionaryAsync(
                x => x.GuildId,
                x => x.GuildName,
                cancellationToken
            );

    /// <inheritdoc />
    public void Create(UserGuildRelation userGuild)
        => _client.Create(userGuild);
}
