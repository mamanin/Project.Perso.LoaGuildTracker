using Azure.Data.Tables;
using Microsoft.Extensions.Options;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Options;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Abstractions;
using WildGrowth.Repositories.Tables.Clients;
using WildGrowth.Repositories.Tables.Extensions;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="UserAccessRole"/> entity.
/// </summary>
public class UserAccessRoleRepository : TableStorageRepository<UserAccessRole>, IUserAccessRoleRepository
{
    public UserAccessRoleRepository(ITableContext context, NotifyingTableServiceClient serviceClient, IOptions<TableStorageOptions> options)
        : base(context, serviceClient, options.Value.UserAccessRolesTableName) { }

    /// <inheritdoc />
    public async Task<UserAccessRole[]> GetUserAccessRolesAsync(Guid userId, string[] paths, CancellationToken cancellationToken = default)
        => await QueryAsync(
                CreateQueryFilter(s => s
                    .WithPartitionKey(userId.ToString())
                    .And()
                    .In(paths.Select(path => string.Empty.WithRowKey(path)))),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<UserAccessRole[]> GetUserAccessRolesWithBaseAsync(Guid userId, string[] paths, CancellationToken cancellationToken = default)
        => await QueryAsync(
                CreateQueryFilter(s => s
                    .WithPartitionKey(userId.ToString())
                    .And()
                    .In(paths.Select(path => string.Empty.WithRowKeyStartsWith(path)))),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public Task CreateManyAsync(UserAccessRole[] userAccessRoles, CancellationToken cancellationToken = default)
        => ExecuteTransactionAsync(userAccessRoles.Select(uar => new TableTransactionAction(TableTransactionActionType.UpsertReplace, uar)), cancellationToken);

    /// <inheritdoc />
    public Task RemoveManyAsync(UserAccessRole[] userAccessRoles, CancellationToken cancellationToken = default)
        => ExecuteTransactionAsync(userAccessRoles.Select(uar => new TableTransactionAction(TableTransactionActionType.Delete, uar)), cancellationToken);
}
