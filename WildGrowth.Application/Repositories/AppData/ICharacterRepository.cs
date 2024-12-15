using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Repositories.AppData;

/// <summary>
///     Interface for the <see cref="Character"/> entity.
/// </summary>
public interface ICharacterRepository
{
    /// <summary>
    ///     Add a <see cref="Character"/> entities.
    /// </summary>
    /// <param name="character"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<CharacterResponse> CreateCharacterAsync(Character character, CancellationToken cancellationToken);
}
