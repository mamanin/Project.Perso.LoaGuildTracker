using Azure.Data.Tables;
using Microsoft.Extensions.Options;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Options;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Abstractions;
using WildGrowth.Repositories.Tables.Clients;
using WildGrowth.Repositories.Tables.Models;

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
                CreateQueryFilter(filter => filter
                    .Where(nameof(UserAccessRole.PartitionKey), userId.ToString())
                    .And()
                    .Any(paths, path => TableFilter.WhereQuery(nameof(UserAccessRole.RowKey), path))),
                cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<UserAccessRole[]> GetUserAccessRolesWithBaseAsync(Guid userId, string[] paths, CancellationToken cancellationToken = default)
    {
        return await QueryAsync(
                CreateQueryFilter(filter => filter
                    .Where(nameof(UserAccessRole.PartitionKey), userId.ToString())
                    .And()
                    .Any(paths, path => TableFilter.StartWithQuery(nameof(UserAccessRole.RowKey), path))),
                cancellationToken)
            .ToArrayAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task CreateManyAsync(UserAccessRole[] userAccessRoles, CancellationToken cancellationToken = default)
        => ExecuteTransactionAsync(userAccessRoles.Select(uar => new TableTransactionAction(TableTransactionActionType.UpsertReplace, uar)), cancellationToken);

    /// <inheritdoc />
    public Task RemoveManyAsync(UserAccessRole[] userAccessRoles, CancellationToken cancellationToken = default)
        => ExecuteTransactionAsync(userAccessRoles.Select(uar => new TableTransactionAction(TableTransactionActionType.Delete, uar)), cancellationToken);
}
