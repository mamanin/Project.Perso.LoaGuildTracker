using System.Reflection;

namespace WildGrowth.Core.Mediator.Configurations;

/// <summary>
///     Discovery configuration for the mediator.
/// </summary>
public class DiscoveryConfiguration
{
    /// <summary>
    ///     Registers assemblies for discovery in the mediator.
    /// </summary>
    public List<Assembly> Assemblies { get; } = [];

    /// <summary>
    ///     Registers an assembly for discovery in the mediator.
    /// </summary>
    /// <param name="assembly"></param>
    /// <returns></returns>
    public DiscoveryConfiguration RegisterAssembly(Assembly assembly)
    {
        Assemblies.Add(assembly);
        return this;
    }
}
