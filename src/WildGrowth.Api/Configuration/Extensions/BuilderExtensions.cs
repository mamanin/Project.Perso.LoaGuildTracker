using Azure.Core.Extensions;

namespace WildGrowth.Configuration.Extensions;

/// <summary>
///     Extensions to handle application builder properties.
/// </summary>
public static class BuilderExtensions
{
    /// <summary>
    ///     Apply different registrations based on a condition.
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="condition"></param>
    /// <param name="devRegistrations"></param>
    /// <param name="defaultRegistrations"></param>
    /// <typeparam name="TBuilder"></typeparam>
    public static void ApplyConditionalRegistrations<TBuilder>(
        this TBuilder builder,
        bool condition,
        Action<TBuilder> devRegistrations,
        Action<TBuilder>? defaultRegistrations = null)
        where TBuilder : IHostApplicationBuilder
    {
        if (condition)
        {
            devRegistrations(builder);
        }
        else
        {
            defaultRegistrations?.Invoke(builder);
        }
    }

    /// <summary>
    ///     Apply different Azure registrations based on a condition.
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="condition"></param>
    /// <param name="devRegistrations"></param>
    /// <param name="defaultRegistrations"></param>
    /// <typeparam name="TBuilder"></typeparam>
    public static void ApplyConditionalAzureRegistrations<TBuilder>(
        this TBuilder builder,
        bool condition,
        Action<TBuilder> devRegistrations,
        Action<TBuilder>? defaultRegistrations = null)
        where TBuilder : IAzureClientFactoryBuilder
    {
        if (condition)
        {
            devRegistrations(builder);
        }
        else
        {
            defaultRegistrations?.Invoke(builder);
        }
    }
}
