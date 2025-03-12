using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Extensions;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.AppData;

/// <summary>
///     Repository for the <see cref="Character"/> entity.
/// </summary>
public class CharacterRepository : ICharacterRepository
{
    private readonly DbSet<Character> _characters;
    private readonly IMapperProvider _mapperProvider;

    public CharacterRepository(IApplicationContext context, IMapperProvider mapperProvider)
    {
        _characters = context.Characters ?? throw new ArgumentNullException(nameof(context));
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
    }

    /// <inheritdoc />
    public async Task<Character?> GetEntityAsync(Guid id, CancellationToken cancellationToken = default)
        => await _characters
            .FindAsync([$"{DocumentType.CharacterDocument}|{id}"], cancellationToken);

    /// <inheritdoc />
    public async Task<T?> GetAsync<T>(Guid id, CancellationToken cancellationToken = default)
        => await _characters
            .AsNoTracking()
            .Where(x => x.Id == $"{DocumentType.CharacterDocument}|{id}")
            .ProjectTo<T>(_mapperProvider)
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<T[]> GetManyAsync<T>(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
        => await _characters
            .AsNoTracking()
            .Where(x => ids.Select(id => $"{DocumentType.CharacterDocument}|{id}").Contains(x.Id))
            .ProjectTo<T>(_mapperProvider)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<CharacterResponse> CreateAsync(Character character, CancellationToken cancellationToken = default)
    {
        var result = await _characters
            .AddAsync(character, cancellationToken);

        return result.Entity
            .MapTo<CharacterResponse>(_mapperProvider);
    }
}
