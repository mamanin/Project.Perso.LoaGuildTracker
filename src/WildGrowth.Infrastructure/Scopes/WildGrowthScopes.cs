using System.Collections.Immutable;

namespace WildGrowth.Infrastructure.Scopes;

/// <summary>
///     Scopes for WildGrowth.
/// </summary>
public class WildGrowthScopes
{
    /// <summary>
    ///     Scope for reading the configuration.
    /// </summary>
    public const string ReadConfig = "WildGrowth.Read.Config";

    /// <summary>
    ///     All scopes for WildGrowth.
    /// </summary>
    public static IEnumerable<string> All
        => typeof(WildGrowthScopes)
            .GetFields()
            .Where(field => field.Name != nameof(All))
            .Select(field => field.GetValue(null) as string)
            .ToImmutableArray();
}
