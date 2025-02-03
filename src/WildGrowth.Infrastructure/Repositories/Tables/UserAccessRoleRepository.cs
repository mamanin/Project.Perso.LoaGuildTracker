using Azure.Data.Tables;
using Microsoft.Extensions.Options;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Options;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Abstractions;
using WildGrowth.Repositories.Tables.Clients;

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
        => await GetPartitionItemsAsync(userId.ToString(), paths, cancellationToken)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public Task CreateManyAsync(UserAccessRole[] userAccessRoles, CancellationToken cancellationToken = default)
        => ExecuteTransactionAsync(TableTransactionActionType.UpsertReplace, userAccessRoles, cancellationToken);

    /// <inheritdoc />
    public Task RemoveManyAsync(UserAccessRole[] userAccessRoles, CancellationToken cancellationToken = default)
        => ExecuteTransactionAsync(TableTransactionActionType.Delete, userAccessRoles, cancellationToken);
}
