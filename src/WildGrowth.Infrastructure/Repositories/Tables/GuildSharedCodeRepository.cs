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
    public async Task<GuildSharedCode?> GetByCodeAsync(Guid sharedCode, CancellationToken cancellationToken = default)
        => await _guildSharedCodes
            .AsQueryable()
            .Where(nameof(GuildSharedCode.SharedCode), sharedCode.ToString(), typeof(Guid))
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<GuildSharedCode?> GetCodeAsync(Guid guildId, CancellationToken cancellationToken = default)
        => await _guildSharedCodes
            .AsQueryable()
            .Where(nameof(GuildSharedCode.PartitionKey), guildId.ToString())
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public void Create(GuildSharedCode guildSharedCode)
        => _guildSharedCodes.Create(guildSharedCode);
}
