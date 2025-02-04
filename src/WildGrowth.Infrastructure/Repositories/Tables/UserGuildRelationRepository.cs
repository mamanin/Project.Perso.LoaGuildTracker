using Microsoft.Extensions.Options;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Options;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Abstractions;
using WildGrowth.Repositories.Tables.Clients;
using WildGrowth.Repositories.Tables.Extensions;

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
                TableQueryFilterExtensions.TableQueryFilter
                    .WithRowKey(guildId.ToString()),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Dictionary<Guid, string>> GetDictionaryByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var result = await QueryAsync(
                TableQueryFilterExtensions.TableQueryFilter
                    .WithPartitionKey(userId.ToString()),
                cancellationToken)
            .ToListAsync(cancellationToken);

        return result.ToDictionary(
            x => x.GuildId,
            x => x.GuildName
        );
    }

    /// <inheritdoc />
    public new Task CreateAsync(UserGuildRelation userGuild, CancellationToken cancellationToken)
        => base.CreateAsync(userGuild, cancellationToken);
}
