using Microsoft.Extensions.Options;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Infrastructure.Clients;
using WildGrowth.Infrastructure.Options;
using WildGrowth.Infrastructure.Repositories.Tables.Abstrations;

namespace WildGrowth.Infrastructure.Repositories.Tables;

/// <summary>
///     Represents a repository for a <see cref="UserGuildRelation"/>.
/// </summary>
public class UserGuildRelationRepository : TableStorageRepository<UserGuildRelation>, IUserGuildRelationRepository
{
    public UserGuildRelationRepository(ITableContext context, NotifyingTableServiceClient serviceClient, IOptions<TableStorageOptions> options)
        : base(context, serviceClient, options.Value.UserGuildTableName) { }
    
    /// <inheritdoc />
    public Task<bool> HasRelationAsync(Guid partitionKey, Guid rowKey)
        => CheckIfExistsAsync(partitionKey.ToString(), rowKey.ToString());

    /// <inheritdoc />
    public new Task CreateAsync(UserGuildRelation userGuild, CancellationToken cancellationToken)
        => base.CreateAsync(userGuild, cancellationToken);
}