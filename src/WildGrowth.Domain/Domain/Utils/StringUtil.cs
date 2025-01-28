namespace WildGrowth.Domain.Domain.Utils;

/// <summary>
///     Utility class for string operations.
/// </summary>
public static class StringUtil
{
    /// <summary>
    ///     Capitalizes the first letter of the input string.
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public static string CapitalizeFirstLetter(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        return char.ToUpper(input[0]) + input[1..].ToLower();
    }
}
