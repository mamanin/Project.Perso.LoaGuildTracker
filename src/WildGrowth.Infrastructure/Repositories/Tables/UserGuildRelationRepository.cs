using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Core.TableSet.Extensions;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.Tables;

/// <summary>
///     Repository for the <see cref="UserGuildRelation"/> entity.
/// </summary>
public class UserGuildRelationRepository : IUserGuildRelationRepository
{
    private readonly ITableSet<UserGuildRelation> _userGuildRelations;

    public UserGuildRelationRepository(ITableContext context)
    {
        _userGuildRelations = context.UserGuildRelations ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<bool> ExistsAsync(Guid userId, Guid guildId, CancellationToken cancellationToken = default)
        => await _userGuildRelations
            .AsQueryable()
            .Where(nameof(UserGuildRelation.PartitionKey), userId.ToString())
            .Where(nameof(UserGuildRelation.RowKey), guildId.ToString())
            .AnyAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<UserGuildRelation?> FindAsync(Guid userId, Guid guildId, CancellationToken cancellationToken = default)
        => await _userGuildRelations
            .AsQueryable()
            .Where(nameof(UserGuildRelation.PartitionKey), userId.ToString())
            .Where(nameof(UserGuildRelation.RowKey), guildId.ToString())
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<UserGuildRelation[]> ListByGuildAsync(Guid guildId, CancellationToken cancellationToken = default)
        => await _userGuildRelations
            .AsQueryable()
            .Where(nameof(UserGuildRelation.RowKey), guildId.ToString())
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Dictionary<Guid, string>> ListByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _userGuildRelations
            .AsQueryable()
            .Where(nameof(UserGuildRelation.PartitionKey), userId.ToString())
            .ToDictionaryAsync(
                x => x.GuildId,
                x => x.GuildName,
                cancellationToken: cancellationToken
            );

    /// <inheritdoc />
    public void Create(UserGuildRelation userGuild)
        => _userGuildRelations.Create(userGuild);
}
