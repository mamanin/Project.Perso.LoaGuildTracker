namespace WildGrowth.Core.Mediator.Configurations;

/// <summary>
///     The Mediator configuration.
/// </summary>
public sealed class MediatorConfiguration
{
    /// <summary>
    ///     The policy configuration.
    /// </summary>
    /// <remarks>
    ///     This configuration allows you to register policies that can be applied to the Mediator's operations.
    ///     Configurable policies:
    ///     <list type="bullet">
    ///         <item>
    ///             <description>Logging configuration</description>
    ///         </item>
    ///     </list>
    /// </remarks>
    public PoliciesConfiguration Policies { get; } = new();

    /// <summary>
    ///     The discovery configuration.
    /// </summary>
    /// <remarks>
    ///     This configuration allows you to define how the Mediator discovers the services it will use.
    ///     Configurable discovery:
    ///     <list type="bullet">
    ///         <item>
    ///             <description>Assemblies</description>
    ///         </item>
    ///     </list>
    /// </remarks>
    public DiscoveryConfiguration Discovery { get; } = new();

    /// <summary>
    ///     The behavior configuration.
    /// </summary>
    /// <remarks>
    ///     This configuration allows you to define the behavior of the Mediator.
    ///     Configurable behaviors:
    ///     <list type="bullet">
    ///         <item>
    ///             <description>Register behaviors</description>
    ///         </item>
    ///     </list>
    /// </remarks>
    public BehaviorConfiguration Behavior { get; } = new();
}
