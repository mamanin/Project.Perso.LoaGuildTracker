using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Infrastructure.Repositories.AppData;

/// <summary>
///     Repository for the <see cref="Character"/> entity.
/// </summary>
public class CharacterRepository : ICharacterRepository
{
    private readonly DbSet<Character> _characters;

    public CharacterRepository(IApplicationContext context)
    {
        _characters = context.Characters;
    }

    /// <inheritdoc />
    public async Task<CharacterResponse> AddCharacterAsync(Character character, CancellationToken cancellationToken = default)
    {
        var result = await _characters
            .AddAsync(character, cancellationToken);

        return result
            .MapTo<CharacterResponse>();
    }
}
