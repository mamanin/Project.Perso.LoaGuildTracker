using WildGrowth.Application.Providers.Definitions;
using WildGrowth.Application.Repositories.Relations.Abstractions;

namespace WildGrowth.Application.Providers;

/// <summary>
///     Provider for the <see cref="IRelationRepository"/>.
/// </summary>
public interface IRelationRepositoryProvider
{
    /// <summary>
    ///     Get the <see cref="IRelationRepository"/> based on the <see cref="RoutesPathTypes"/>.
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public IRelationRepository GetRequiredRelationRepository(RoutesPathTypes type);
}
