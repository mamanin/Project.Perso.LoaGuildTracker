namespace WildGrowth.Application.Providers.Definitions;

/// <summary>
///     Constants for the routes paths.
/// </summary>
public enum RoutesPathTypes
{
    Configuration,
    Characters
}

/// <summary>
///     Extensions for the <see cref="RoutesPathTypes"/>.
/// </summary>
public static class RoutesPathTypesExtensions
{
    /// <summary>
    ///     Get the <see cref="RoutesPathTypes"/> from the given path.
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static (RoutesPathTypes Type, string EndpointPath) GetRoutesPath(this string path)
        => path switch
        {
            _ when path.StartsWith($"{RoutesPathConstants.GroupPath}{RoutesPathConstants.Configuration}")
                => (RoutesPathTypes.Configuration, RoutesPathConstants.Configuration),
            _ when path.StartsWith($"{RoutesPathConstants.GroupPath}{RoutesPathConstants.Characters}")
                => (RoutesPathTypes.Characters, RoutesPathConstants.Characters),
            _ => throw new ArgumentOutOfRangeException(nameof(path))
        };
}
