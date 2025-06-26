using System.Reflection;

namespace WildGrowth.Core.Mapper.Configurations;

/// <summary>
///     Discovery configuration for the mapper provider.
/// </summary>
public class DiscoveryConfiguration
{
    /// <summary>
    ///     Registers assemblies for discovery in the mapper provider.
    /// </summary>
    public List<Assembly> Assemblies { get; } = [];

    /// <summary>
    ///     Registers an assembly for discovery in the mapper provider.
    /// </summary>
    /// <param name="assembly"></param>
    /// <returns></returns>
    public DiscoveryConfiguration RegisterAssembly(Assembly assembly)
    {
        Assemblies.Add(assembly);
        return this;
    }
}
