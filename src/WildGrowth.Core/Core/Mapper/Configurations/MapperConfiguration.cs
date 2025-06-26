namespace WildGrowth.Core.Mapper.Configurations;

/// <summary>
///     The Mapper configuration.
/// </summary>
public class MapperConfiguration
{
    /// <summary>
    ///     The discovery configuration.
    /// </summary>
    /// <remarks>
    ///     This configuration allows you to define how the Mapper provider discovers the mappers it will use.
    ///     Configurable discovery:
    ///     <list type="bullet">
    ///         <item>
    ///             <description>Assemblies</description>
    ///         </item>
    ///     </list>
    /// </remarks>
    public DiscoveryConfiguration Discovery { get; } = new();
}
