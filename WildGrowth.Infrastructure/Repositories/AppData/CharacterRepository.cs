using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Infrastructure.Extensions;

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
    public async Task<Character?> GetEntityByIdAsync(Guid characterId, CancellationToken cancellationToken = default)
        => await _characters.FindAsync([$"{DocumentType.CharacterDocument}|{characterId}"], cancellationToken: cancellationToken);

    /// <inheritdoc />
    public async Task<IEnumerable<CharacterResponse>> GetAllInAsync(IEnumerable<string> ids, CancellationToken cancellationToken = default) 
        => await _characters
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .ProjectTo<CharacterResponse>()
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<CharacterResponse> CreateAsync(Character character, CancellationToken cancellationToken = default)
    {
        var result = await _characters
            .AddAsync(character, cancellationToken);

        return result.Entity
            .MapTo<CharacterResponse>();
    }
}
