using System.Globalization;
using WildGrowth.Options.Abstractions;

namespace WildGrowth.Configuration;

/// <summary>
///     Extensions to handle application properties.
/// </summary>
public static class ConfigurationExtensions
{
    /// <summary>
    ///     Retrieve the URI property eventually corresponding to the given key.
    ///     If the key is not found, return null.
    /// </summary>
    /// <param name="configuration">Application configuration properties.</param>
    /// <param name="key">The key corresponding to the requested property.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException">If the key does not exist or in the bad format.</exception>
    public static Uri? GetOptionalUri(this IConfiguration configuration, string key)
    {
        var value = configuration.GetValue<string>(key);
        return value?.ToUri();
    }

    /// <summary>
    ///     Retrieve the URI property corresponding to the given key.
    ///     If the key is not found, throw a <see cref="ArgumentException" />.
    /// </summary>
    /// <param name="configuration">Application configuration properties.</param>
    /// <param name="key">The key corresponding to the requested property.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException">If the key does not exist or in the bad format.</exception>
    public static Uri GetRequiredUri(this IConfiguration configuration, string key)
    {
        var value = configuration.GetValue<string>(key);
        if (value is not null)
            return value.ToUri();

        throw new ArgumentException($"The parameter \"{key}\" was not in the expected uri format");
    }

    /// <summary>
    ///     Try to transfrom the given value into a <see cref="Uri" />.
    ///     If the value is not in the expected format, throw a <see cref="ArgumentException" />.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    private static Uri ToUri(this string value)
    {
        // When working with uri we automatically add "/" at the end if it's not already the case otherwise last segment will be removed when concateneted with subsequent path
        if (Uri.TryCreate(
                value[^1] == '/' ? value : $"{value}/",
                UriKind.RelativeOrAbsolute,
                out var uri
            ))
            return uri;

        throw new ArgumentException($"The parameter \"{value}\" was not in the expected uri format");
    }

    /// <summary>
    ///     Retrieve the string property corresponding to the given key.
    ///     If the key is not found, throw a <see cref="ArgumentException" />.
    /// </summary>
    /// <param name="configuration">Application configuration properties.</param>
    /// <param name="key">The key corresponding to the requested property.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException">If the key does not exist.</exception>
    public static string GetRequiredString(this IConfiguration configuration, string key)
        => configuration.GetRequiredVariable<string>(key);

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
    ///     Retrieve the int property corresponding to the given key.
    ///     If the key is not found, throw a <see cref="ArgumentException" />.
    /// </summary>
    /// <param name="configuration">Application configuration properties.</param>
    /// <param name="key">The key corresponding to the requested property.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException">If the key does not exist.</exception>
    public static int GetRequiredInt(this IConfiguration configuration, string key)
        => configuration.GetRequiredVariable<int>(key);

    /// <summary>
    ///     Retrieve a specific string from a list in properties.
    ///     If the key is not found, throw a <see cref="ArgumentException" />.
    /// </summary>
    /// <param name="configuration">Application configuration properties.</param>
    /// <param name="index">The index of the variable in the list.</param>
    /// <param name="splitCharacter">The character used to split the given list into an array.</param>
    /// <param name="key">The key corresponding to the requested property.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException">If the key does not exist.</exception>
    public static string GetRequiredStringFromList(this IConfiguration configuration, char splitCharacter, int index, string key)
    {
        var entries = configuration
            .GetRequiredString(key)
            .Split(splitCharacter);

        if (index < entries.Length)
            return entries[index];

        throw new ArgumentException(
            $"The index \"{index.ToString(CultureInfo.InvariantCulture)}\" does not math the parameter \"{key}\" array length.");
    }

    /// <summary>
    ///     Retrieve the property corresponding to the given key.
    ///     If the key is not found, throw a <see cref="ArgumentException" />.
    /// </summary>
    /// <param name="configuration">Application configuration properties.</param>
    /// <param name="key">The key corresponding to the requested property.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException">If the key does not exist.</exception>
    private static TType GetRequiredVariable<TType>(this IConfiguration configuration, string key)
    {
        var value = configuration.GetValue<TType>(key);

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
