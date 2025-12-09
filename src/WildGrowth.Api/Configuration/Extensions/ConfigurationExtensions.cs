using WildGrowth.Options.Abstractions;

namespace WildGrowth.Configuration.Extensions;

/// <summary>
///     Extensions to handle application properties.
/// </summary>
public static class ConfigurationExtensions
{
    /// <summary>
    ///     Extensions for the <see cref="string"/> type.
    /// </summary>
    /// <param name="value">The value to be converted to a URI.</param>
    extension(string value)
    {
        /// <summary>
        ///     Retrieve the URI property corresponding to the given value.
        ///     If the key is not found, throw a <see cref="ArgumentException"/>.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public Uri GetRequiredUri()
            => ToUri(value);

        /// <summary>
        ///     Try to transform the given value into a <see cref="Uri"/>.
        ///     If the value is not in the expected format, throw a <see cref="ArgumentException"/>.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private Uri ToUri()
        {
            var path = value[^1] is '/'
                ? value
                : $"{value}/";

            return !Uri.TryCreate(path, UriKind.RelativeOrAbsolute, out var uri)
                ? throw new ArgumentException($"The parameter \"{value}\" was not in the expected uri format")
                : uri;
        }
    }

    /// <summary>
    ///     Extensions for the <see cref="IConfiguration"/> interface.
    /// </summary>
    /// <param name="configuration">Application configuration properties.</param>
    extension(IConfiguration configuration)
    {
        /// <summary>
        ///     Retrieve the string property corresponding to the given key or null if the key does not exist.
        ///     If the key is not found, return null.
        /// </summary>
        /// <param name="key">The key corresponding to the requested property.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">If the key does not exist.</exception>
        public string? GetOptionalString(string key)
            => configuration.GetValue<string>(key);

        /// <summary>
        ///     Retrieve the string property corresponding to the given key.
        ///     If the key is not found, throw a <see cref="ArgumentException"/>.
        /// </summary>
        /// <param name="key">The key corresponding to the requested property.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">If the key does not exist.</exception>
        public string GetRequiredString(string key)
        {
            var value = configuration.GetValue<string>(key);

            return value ?? throw new ArgumentException($"The parameter \"{key}\" is missing.");
        }

        /// <summary>
        ///     Retrieve the section corresponding to the given <see cref="ISettingOptions"/>.
        ///     If the section is not found, throw a <see cref="ArgumentException"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        /// <exception cref="ArgumentException">If the key does not exist.</exception>
        public T? GetOptionalSection<T>() where T : ISettingOptions
            => configuration
                .GetSection(T.OptionsKey)
                .Get<T>();

        /// <summary>
        ///     Retrieve the section corresponding to the given <see cref="ISettingOptions"/>.
        ///     If the section is not found, throw a <see cref="ArgumentException"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        /// <exception cref="ArgumentException">If the key does not exist.</exception>
        public T GetRequiredSection<T>() where T : ISettingOptions
        {
            var section = configuration
                .GetSection(T.OptionsKey)
                .Get<T>();

            return section ?? throw new ArgumentException($"The section \"{T.OptionsKey}\" is missing.");
        }

        /// <summary>
        ///     Retrieve the URI property corresponding to the given value.
        ///     If the key is not found, throw a <see cref="ArgumentException"/>.
        /// </summary>
        /// <param name="value">The value to be converted to a URI.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public Uri GetRequiredUri(string value)
            => configuration.GetRequiredString(value).ToUri();
    }
}
