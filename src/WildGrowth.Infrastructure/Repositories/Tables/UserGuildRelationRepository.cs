using Microsoft.Extensions.Options;
using WildGrowth.Application.Persistence;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Domain.Entities.Tables;
using WildGrowth.Infrastructure.Options;
using WildGrowth.Infrastructure.Repositories.Tables.Abstractions;
using WildGrowth.Infrastructure.Repositories.Tables.Clients;

namespace WildGrowth.Infrastructure.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="UserGuildRelation"/> entity.
/// </summary>
public class UserGuildRelationRepository : TableStorageRepository<UserGuildRelation>, IUserGuildRelationRepository
{
    public UserGuildRelationRepository(ITableContext context, NotifyingTableServiceClient serviceClient, IOptions<TableStorageOptions> options)
        : base(context, serviceClient, options.Value.UserGuildTableName) { }

    /// <inheritdoc />
    public async Task<UserGuildRelation[]> GetByGuildAsync(Guid guildId, CancellationToken cancellationToken = default)
        => await GetByRowKeyAsync(guildId.ToString(), cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Dictionary<Guid, string>> GetDictionaryByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var result = await GetByPartitionKeyAsync(userId.ToString(), cancellationToken)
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
