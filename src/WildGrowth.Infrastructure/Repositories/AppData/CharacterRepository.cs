using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Application.Mappers;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Persistence;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Domain.Entities.AppData;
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
    public async Task<Character?> GetEntityAsync(Guid id, CancellationToken cancellationToken = default)
        => await _characters.FindAsync([$"{DocumentType.CharacterDocument}|{id}"], cancellationToken);

    /// <inheritdoc />
    public async Task<T[]> GetManyAsync<T>(IEnumerable<string> ids, CancellationToken cancellationToken = default)
        => await _characters
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .ProjectTo<T>()
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<CharacterResponse> CreateAsync(Character character, CancellationToken cancellationToken = default)
    {
        var result = await _characters
            .AddAsync(character, cancellationToken);

        return result.Entity
            .MapTo<CharacterResponse>();
    }
}
