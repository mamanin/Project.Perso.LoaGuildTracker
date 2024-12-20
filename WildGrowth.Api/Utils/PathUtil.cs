using WildGrowth.Application.Providers.Definitions;

namespace WildGrowth.Api.Utils;

/// <summary>
///     Path utilities.
/// </summary>
public static class PathUtil
{
    /// <summary>
    ///     Parse the path to a dictionary.
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    public static Dictionary<RoutesPathTypes, Guid> ParsePathToDictionary(this string? path)
    {
        var dictionary = new Dictionary<RoutesPathTypes, Guid>();
        
        if (string.IsNullOrWhiteSpace(path)) 
            return dictionary;

        var parts = path.Trim('/').Split('/');
        
        for (var i = 1; i < parts.Length; i += 2)
        {
            if (i + 1 < parts.Length 
                && parts[i].TryParse(out var routePath)
                && routePath.HasValue
                && Guid.TryParse(parts[i + 1], out var guid))
            {
                dictionary[routePath.Value] = guid;
            }
        }

        return dictionary;
    }
}
