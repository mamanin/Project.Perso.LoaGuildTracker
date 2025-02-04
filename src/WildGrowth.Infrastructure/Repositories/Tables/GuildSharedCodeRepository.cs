using Microsoft.Extensions.Options;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Options;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Abstractions;
using WildGrowth.Repositories.Tables.Clients;
using WildGrowth.Repositories.Tables.Extensions;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="GuildSharedCode"/> entity.
/// </summary>
public class GuildSharedCodeRepository : TableStorageRepository<GuildSharedCode>, IGuildSharedCodeRepository
{
    public GuildSharedCodeRepository(ITableContext context, NotifyingTableServiceClient serviceClient, IOptions<TableStorageOptions> options)
        : base(context, serviceClient, options.Value.GuildSharedCodeTableName) { }

    /// <inheritdoc />
    public async Task<GuildSharedCode?> GetByCodeAsync(Guid sharedCode, CancellationToken cancellationToken = default)
        => await QueryAsync(
                TableQueryFilterExtensions.TableQueryFilter
                    .WithProperty(nameof(GuildSharedCode.SharedCode), typeof(Guid), sharedCode.ToString()),
                cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<GuildSharedCode?> GetCodeAsync(Guid guildId, CancellationToken cancellationToken)
        => await QueryAsync(
                TableQueryFilterExtensions.TableQueryFilter
                    .WithPartitionKey(guildId.ToString()),
                cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public new Task CreateAsync(GuildSharedCode guildSharedCode, CancellationToken cancellationToken = default)
        => base.CreateAsync(guildSharedCode, cancellationToken);
}
