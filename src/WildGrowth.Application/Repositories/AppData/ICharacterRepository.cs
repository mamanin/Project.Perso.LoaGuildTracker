using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Repositories.AppData;

/// <summary>
///     Interface for the <see cref="Character"/> entity.
/// </summary>
public interface ICharacterRepository
{
    /// <summary>
    ///     Retrieve a <see cref="Character"/> entities by id.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Character?> GetEntityAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieve a <see cref="Character"/> entities by id.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    Task<T?> GetAsync<T>(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Get all <see cref="Character"/> where the <see cref="Character.CharacterId"/> is contains in the given list.
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<T[]> GetManyAsync<T>(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Add a <see cref="Character"/> entities.
    /// </summary>
    /// <param name="character"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<CharacterResponse> CreateAsync(Character character, CancellationToken cancellationToken = default);
}
