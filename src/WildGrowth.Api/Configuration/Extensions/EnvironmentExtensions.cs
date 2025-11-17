namespace WildGrowth.Configuration.Extensions;

/// <summary>
///     Extension methods for <see cref="IHostEnvironment"/>.
/// </summary>
public static class EnvironmentExtensions
{
    /// <summary>
    ///     Checks if the current host environment name is "Aspire".
    /// </summary>
    /// <param name="environment"></param>
    /// <returns></returns>
    public static bool IsAspire(this IHostEnvironment environment)
        => environment.IsEnvironment("Aspire");

    /// <summary>
    ///     Checks if the current host environment is either "Aspire" or "Development".
    /// </summary>
    /// <param name="environment"></param>
    /// <returns></returns>
    public static bool IsLocal(this IHostEnvironment environment)
        => environment.IsAspire() || environment.IsDevelopment();
}
