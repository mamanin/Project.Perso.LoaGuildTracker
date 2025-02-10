using Microsoft.Extensions.Options;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Options;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Abstractions;
using WildGrowth.Repositories.Tables.Clients;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="UserGuildRelation"/> entity.
/// </summary>
public class UserGuildRelationRepository : TableStorageRepository<UserGuildRelation>, IUserGuildRelationRepository
{
    public UserGuildRelationRepository(ITableContext context, NotifyingTableServiceClient serviceClient, IOptions<TableStorageOptions> options)
        : base(context, serviceClient, options.Value.UserGuildTableName) { }

    /// <inheritdoc />
    public async Task<UserGuildRelation[]> GetByGuildAsync(Guid guildId, CancellationToken cancellationToken = default)
        => await QueryAsync(
                CreateQueryFilter(filter => filter.Where(nameof(UserGuildRelation.RowKey), guildId.ToString())),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Dictionary<Guid, string>> GetDictionaryByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var result = await QueryAsync(
                CreateQueryFilter(filter => filter.Where(nameof(UserGuildRelation.PartitionKey), userId.ToString())),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

        return result.ToDictionary(
            x => x.GuildId,
            x => x.GuildName
        );
    }

    /// <inheritdoc />
    public new Task CreateAsync(UserGuildRelation userGuild, CancellationToken cancellationToken = default)
        => base.CreateAsync(userGuild, cancellationToken);
}
