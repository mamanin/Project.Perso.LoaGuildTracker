using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Persistence;
using WildGrowth.Repositories.Tables.Abstractions;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="GuildSharedCode"/> entity.
/// </summary>
public class GuildSharedCodeRepository : BaseTableRepository, IGuildSharedCodeRepository
{
    private readonly ITableSet<GuildSharedCode> _client;

    public GuildSharedCodeRepository(ITableContext context)
    {
        _client = context.GuildSharedCodes ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<GuildSharedCode?> GetByCodeAsync(Guid sharedCode, CancellationToken cancellationToken = default)
        => await _client
            .QueryAsync(
                CreateQueryFilter(filter => filter.Where(nameof(GuildSharedCode.SharedCode), sharedCode.ToString(), typeof(Guid))),
                cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<GuildSharedCode?> GetCodeAsync(Guid guildId, CancellationToken cancellationToken = default)
        => await _client
            .QueryAsync(
                CreateQueryFilter(filter => filter.Where(nameof(GuildSharedCode.PartitionKey), guildId.ToString())),
                cancellationToken)
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public void Create(GuildSharedCode guildSharedCode)
        => _client.Create(guildSharedCode);
}
