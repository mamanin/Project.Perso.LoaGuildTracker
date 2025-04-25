using WildGrowth.Options.Abstractions;

namespace WildGrowth.Configuration;

/// <summary>
///     Extensions to handle application properties.
/// </summary>
public static class ConfigurationExtensions
{
    /// <summary>
    ///     Retrieve the URI property corresponding to the given value.
    ///     If the key is not found, throw a <see cref="ArgumentException" />.
    /// </summary>
    /// <param name="value">The value to be converted to a URI.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static Uri GetRequiredUri(this string value)
        => ToUri(value);

    /// <summary>
    ///     Retrieve the URI property corresponding to the given value.
    ///     If the key is not found, throw a <see cref="ArgumentException" />.
    /// </summary>
    /// <param name="configuration">Application configuration properties.</param>
    /// <param name="value">The value to be converted to a URI.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static Uri GetRequiredUri(this IConfiguration configuration, string value)
        => configuration.GetRequiredString(value).ToUri();
    
    /// <summary>
    ///     Try to transfrom the given value into a <see cref="Uri" />.
    ///     If the value is not in the expected format, throw a <see cref="ArgumentException" />.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    private static Uri ToUri(this string value)
    {
        if (!Uri.TryCreate(value[^1] == '/' ? value : $"{value}/", UriKind.RelativeOrAbsolute, out var uri))
            throw new ArgumentException($"The parameter \"{value}\" was not in the expected uri format");

        return uri;
    }

    /// <summary>
    ///     Retrieve the string property corresponding to the given key or null if the key does not exist.
    ///     If the key is not found, return null.
    /// </summary>
    /// <param name="configuration">Application configuration properties.</param>
    /// <param name="key">The key corresponding to the requested property.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException">If the key does not exist.</exception>
    public static string? GetOptionalString(this IConfiguration configuration, string key)
        => configuration.GetValue<string>(key);

    /// <summary>
    ///     Retrieve the string property corresponding to the given key.
    ///     If the key is not found, throw a <see cref="ArgumentException" />.
    /// </summary>
    /// <param name="configuration">Application configuration properties.</param>
    /// <param name="key">The key corresponding to the requested property.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException">If the key does not exist.</exception>
    public static string GetRequiredString(this IConfiguration configuration, string key)
    {
        var value = configuration.GetValue<string>(key);

        if (value is null)
            throw new ArgumentException($"The parameter \"{key}\" is missing.");

        return value;
    }
    
    /// <summary>
    ///     Retrieve the section corresponding to the given <see cref="ISettingOptions"/>.
    ///     If the section is not found, throw a <see cref="ArgumentException" />.
    /// </summary>
    /// <param name="configuration"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    /// <exception cref="ArgumentException">If the key does not exist.</exception>
    public static T? GetOptionalSection<T>(this IConfiguration configuration) where T : ISettingOptions
        => configuration
            .GetSection(T.OptionsKey)
            .Get<T>();

    /// <summary>
    ///     Retrieve the section corresponding to the given <see cref="ISettingOptions"/>.
    ///     If the section is not found, throw a <see cref="ArgumentException" />.
    /// </summary>
    /// <param name="configuration"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    /// <exception cref="ArgumentException">If the key does not exist.</exception>
    public static T GetRequiredSection<T>(this IConfiguration configuration) where T : ISettingOptions
    {
        var section = configuration
            .GetSection(T.OptionsKey)
            .Get<T>();
        
        if (section is null)
            throw new ArgumentException($"The section \"{T.OptionsKey}\" is missing.");

        return section;
    }
}
