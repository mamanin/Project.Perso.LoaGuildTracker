using System.Collections.Frozen;
using WildGrowth.Application.Providers;
using WildGrowth.Application.Providers.Definitions;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Application.Repositories.Tables.Abstractions;

namespace WildGrowth.Infrastructure.Providers;

/// <summary>
///     Provider for the <see cref="IRelationRepository"/>.
/// </summary>
public class RelationRepositoryProvider : IRelationRepositoryProvider
{
    private readonly FrozenDictionary<RoutesPathTypes, IRelationRepository> _repositories;

    public RelationRepositoryProvider(IEnumerable<IRelationRepository> repositories)
    {
        _repositories = repositories.ToFrozenDictionary(RegisterRepositories);
    }

    /// <summary>
    ///     Registers the repositories.
    /// </summary>
    /// <param name="repository"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    private static RoutesPathTypes RegisterRepositories(IRelationRepository repository)
        => repository switch
        {
            IUserCharacterRelationRepository => RoutesPathTypes.Characters,
            IUserGuildRelationRepository => RoutesPathTypes.Guilds,
            IGuildCharacterRelationRepository => RoutesPathTypes.GuildCharacter,
            _ => throw new ArgumentOutOfRangeException(nameof(repository))
        };

    /// <inheritdoc />
    public IRelationRepository GetRequiredRelationRepository(RoutesPathTypes type)
        => _repositories.TryGetValue(type, out var repository)
            ? repository
            : throw new InvalidOperationException($"No repository found for the type {type}.");
}
