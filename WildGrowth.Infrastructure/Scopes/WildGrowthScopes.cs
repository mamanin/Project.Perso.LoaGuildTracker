using System.Collections.Immutable;

namespace WildGrowth.Infrastructure.Scopes;

public class WildGrowthScopes
{
    public const string ReadConfig = "WildGrowth.Read.Config";

    public static IEnumerable<string> All
        => typeof(WildGrowthScopes)
            .GetFields()
            .Where(field => field.Name != nameof(All))
            .Select(field => field.GetValue(null) as string)
            .ToImmutableArray();
}
