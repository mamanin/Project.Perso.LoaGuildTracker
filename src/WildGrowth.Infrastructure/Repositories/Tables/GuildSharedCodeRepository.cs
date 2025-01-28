using Microsoft.Extensions.Options;
using WildGrowth.Application.Persistence;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Domain.Entities.Tables;
using WildGrowth.Infrastructure.Options;
using WildGrowth.Infrastructure.Repositories.Tables.Abstractions;
using WildGrowth.Infrastructure.Repositories.Tables.Clients;

namespace WildGrowth.Infrastructure.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="GuildSharedCode"/> entity.
/// </summary>
public class GuildSharedCodeRepository : TableStorageRepository<GuildSharedCode>, IGuildSharedCodeRepository
{
    public GuildSharedCodeRepository(ITableContext context, NotifyingTableServiceClient serviceClient, IOptions<TableStorageOptions> options)
        : base(context, serviceClient, options.Value.GuildSharedCodeTableName) { }

    /// <inheritdoc />
    public Task<GuildSharedCode?> GetByCodeAsync(Guid sharedCode, CancellationToken cancellationToken = default)
        => GetOneWithFilterAsync($"{nameof(GuildSharedCode.SharedCode)} eq guid'{sharedCode.ToString()}'", cancellationToken);

    /// <inheritdoc />
    public async Task<GuildSharedCode?> GetCodeAsync(Guid guildId, CancellationToken cancellationToken)
        => await GetByPartitionKeyAsync(guildId.ToString(), cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public new Task CreateAsync(GuildSharedCode guildSharedCode, CancellationToken cancellationToken = default)
        => base.CreateAsync(guildSharedCode, cancellationToken);
}
