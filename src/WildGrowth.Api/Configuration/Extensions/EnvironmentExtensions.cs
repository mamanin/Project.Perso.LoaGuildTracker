namespace WildGrowth.Configuration.Extensions;

/// <summary>
///     Extension methods for <see cref="IHostEnvironment"/>.
/// </summary>
public static class EnvironmentExtensions
{
    /// <param name="environment"></param>
    extension(IHostEnvironment environment)
    {
        /// <summary>
        ///     Checks if the current host environment name is "Aspire".
        /// </summary>
        /// <returns></returns>
        public bool IsAspire()
            => environment.IsEnvironment("Aspire");

        /// <summary>
        ///     Checks if the current host environment is either "Aspire" or "Development".
        /// </summary>
        /// <returns></returns>
        public bool IsLocal()
            => environment.IsAspire() || environment.IsDevelopment();
    }
}
