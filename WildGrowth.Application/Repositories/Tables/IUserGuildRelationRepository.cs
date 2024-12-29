using WildGrowth.Application.Repositories.Tables.Abstractions;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Repositories.Tables;

/// <summary>
///     Represents a repository for a <see cref="UserGuildRelation"/>.
/// </summary>
public interface IUserGuildRelationRepository : IRelationRepository
{
    /// <summary>
    ///     Get the list of <see cref="Guild"/> related to a <see cref="User"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Dictionary<Guid, string>> GetDictionaryByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    
    /// <summary>
    ///     Creates a new <see cref="UserGuildRelation"/>.
    /// </summary>
    /// <param name="userGuild"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task CreateAsync(UserGuildRelation userGuild, CancellationToken cancellationToken);
}
