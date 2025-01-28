using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Domain.Domain.Entities.AppData;

namespace WildGrowth.Application.Repositories.AppData;

/// <summary>
///     Interface for the <see cref="Guild"/> entity.
/// </summary>
public interface IGuildRepository
{
    /// <summary>
    ///     Get a <see cref="Guild"/> entity by its id.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GuildResponse?> GetAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    ///     Add a <see cref="Guild"/> entities.
    /// </summary>
    /// <param name="guild"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<GuildResponse> CreateAsync(Guild guild, CancellationToken cancellationToken);
}
