using Azure.Data.Tables;
using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Core.TableSet.Extensions;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="GuildSharedCode"/> entity.
/// </summary>
public class GuildSharedCodeRepository : IGuildSharedCodeRepository
{
    private readonly ITableSet<GuildSharedCode> _guildSharedCodes;

    public GuildSharedCodeRepository(ITableContext context)
    {
        _guildSharedCodes = context.GuildSharedCodes ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<GuildSharedCode?> GetAsync(Guid guildId, CancellationToken cancellationToken = default)
        => await _guildSharedCodes
            .AsQueryable()
            .Where(nameof(GuildSharedCode.PartitionKey), guildId.ToString())
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<GuildSharedCode?> GetByCodeAsync(Guid sharedCode, CancellationToken cancellationToken = default)
        => await _guildSharedCodes
            .AsQueryable()
            .Where(nameof(GuildSharedCode.RowKey), sharedCode.ToString())
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<GuildSharedCode[]> ListAsync(Guid guildId, CancellationToken cancellationToken = default)
        => await _guildSharedCodes
            .AsQueryable()
            .Where(nameof(GuildSharedCode.PartitionKey), guildId.ToString())
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public void Create(GuildSharedCode guildSharedCode)
        => _guildSharedCodes.Create(guildSharedCode);

    /// <inheritdoc />
    public void RemoveMany(IEnumerable<GuildSharedCode> guildSharedCodes)
        => _guildSharedCodes.RegisterActions(TableTransactionActionType.Delete, guildSharedCodes);
}
