using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Infrastructure.Repositories.AppData;

public class CharacterRepository : ICharacterRepository
{
    private readonly DbSet<Character> _characters;

    public CharacterRepository(IApplicationContext context)
    {
        _characters = context.Characters;
    }

    public async Task<CharacterResponse> CreateCharacterAsync(Character character, CancellationToken cancellationToken = default)
    {
        var result = await _characters
            .AddAsync(character, cancellationToken);

        return result
            .MapTo<CharacterResponse>();
    }
}
