using System.Collections.Frozen;
using WildGrowth.Application.Providers;
using WildGrowth.Application.Providers.Definitions;
using WildGrowth.Application.Repositories.Relations;
using WildGrowth.Application.Repositories.Relations.Abstractions;

namespace WildGrowth.Infrastructure.Providers;

/// <summary>
///     Provider for the <see cref="IAgentRelationRepository"/>.
/// </summary>
public class AgentRelationProvider : IAgentRelationProvider
{
    private readonly FrozenDictionary<RoutesPathTypes, IAgentRelationRepository> _repositories;
    
    public AgentRelationProvider(IEnumerable<IAgentRelationRepository> repositories)
    {
        _repositories = RegisterRepositories(repositories);
    }
    
    /// <summary>
    ///     Registers the repositories.
    /// </summary>
    /// <param name="repositories"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    private static FrozenDictionary<RoutesPathTypes, IAgentRelationRepository> RegisterRepositories(IEnumerable<IAgentRelationRepository> repositories)
        => repositories
            .ToDictionary(
                repository => repository switch
                {
                    IUserCharacterRelationRepository => RoutesPathTypes.Characters,
                    _ => throw new ArgumentOutOfRangeException(nameof(repository))
                },
                repository => repository
            )
            .ToFrozenDictionary();
    
    /// <inheritdoc />
    public IAgentRelationRepository GetRequiredAgentRelationRepository(RoutesPathTypes type)
        => _repositories.TryGetValue(type, out var repository)
            ? repository
            : throw new InvalidOperationException($"No repository found for the type {type}.");
}
