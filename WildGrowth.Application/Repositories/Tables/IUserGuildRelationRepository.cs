using WildGrowth.Application.Repositories.Tables.Abstractions;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Repositories.Tables;

/// <summary>
///     Represents a repository for a <see cref="UserGuildRelation"/>.
/// </summary>
public interface IUserGuildRelationRepository : IRelationRepository
{
    /// <summary>
    ///     Creates a new <see cref="UserGuildRelation"/>.
    /// </summary>
    /// <param name="userGuild"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task CreateAsync(UserGuildRelation userGuild, CancellationToken cancellationToken);
}
