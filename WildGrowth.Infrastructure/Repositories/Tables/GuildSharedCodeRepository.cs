using Microsoft.Extensions.Options;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Infrastructure.Clients;
using WildGrowth.Infrastructure.Options;
using WildGrowth.Infrastructure.Repositories.Tables.Abstrations;

namespace WildGrowth.Infrastructure.Repositories.Tables;

/// <summary>
///     Represents a repository for a <see cref="GuildSharedCode"/>.
/// </summary>
public class GuildSharedCodeRepository : TableStorageRepository<GuildSharedCode>, IGuildSharedCodeRepository
{
    public GuildSharedCodeRepository(ITableContext context, NotifyingTableServiceClient serviceClient, IOptions<TableStorageOptions> options)
        : base(context, serviceClient, options.Value.GuildSharedCodeTableName) { }
    
    /// <inheritdoc />
    public new Task CreateAsync(GuildSharedCode guildSharedCode, CancellationToken cancellationToken = default)
        => base.CreateAsync(guildSharedCode, cancellationToken);
}