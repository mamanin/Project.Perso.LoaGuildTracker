using WildGrowth.Application.Providers.Definitions;
using WildGrowth.Application.Repositories.Relations.Abstractions;

namespace WildGrowth.Application.Providers;

/// <summary>
///     Provider for the <see cref="IAgentRelationRepository"/>.
/// </summary>
public interface IAgentRelationProvider
{
    /// <summary>
    ///     Get the <see cref="IAgentRelationRepository"/> based on the <see cref="RoutesPathTypes"/>.
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public IAgentRelationRepository GetRequiredAgentRelationRepository(RoutesPathTypes type);
}
