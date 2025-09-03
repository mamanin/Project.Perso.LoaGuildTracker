using System.Text.RegularExpressions;

namespace WildGrowth.AccessManagement.Utils;

/// <summary>
///     Utility class for regex.
/// </summary>
public abstract partial record RegexUtil
{
    /// <summary>
    ///     Regex to extract path from the given string.
    /// </summary>
    /// <returns></returns>
    [GeneratedRegex("(?<=^|/)([^/]+)")]
    public static partial Regex PathRegex();
}
