using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Repositories.AppData;

public interface ICharacterRepository
{
    public Task<CharacterResponse> CreateCharacterAsync(Character character, CancellationToken cancellationToken = default);
}
