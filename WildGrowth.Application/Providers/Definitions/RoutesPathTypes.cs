namespace WildGrowth.Application.Providers.Definitions;

/// <summary>
///     Constants for the routes paths.
/// </summary>
public enum RoutesPathTypes
{
    Configuration,
    Characters,
    GuildCharacter,
    Guilds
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
    /// <param name="routePath"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static bool TryParse(this string path, out RoutesPathTypes? routePath)
        => (routePath = path switch
        {
            RoutesPathConstants.Configuration => RoutesPathTypes.Configuration,
            RoutesPathConstants.Characters => RoutesPathTypes.Characters,
            RoutesPathConstants.GuildCharacter => RoutesPathTypes.GuildCharacter,
            RoutesPathConstants.Guilds => RoutesPathTypes.Guilds,
            _ => null
        }) is not null;
}
