using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Repositories.AppData;

/// <summary>
///     Interface for the <see cref="Character"/> entity.
/// </summary>
public interface ICharacterRepository
{
    /// <summary>
    ///     Retrieve a <see cref="Character"/> entities by id.
    /// </summary>
    /// <param name="characterId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Character?> GetEntityByIdAsync(Guid characterId, CancellationToken cancellationToken);
    
    /// <summary>
    ///     Get all <see cref="Character"/> where the <see cref="Character.CharacterId"/> is contains in the given list.
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IEnumerable<CharacterResponse>> GetAllInAsync(IEnumerable<string> ids, CancellationToken cancellationToken);
    
    /// <summary>
    ///     Add a <see cref="Character"/> entities.
    /// </summary>
    /// <param name="character"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<CharacterResponse> CreateAsync(Character character, CancellationToken cancellationToken);
}
