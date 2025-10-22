using WildGrowth.Constants;

namespace WildGrowth.Application.Models.Exceptions;

/// <summary>
///     Exception for Discord related errors.
/// </summary>
public class DiscordException : Exception
{
    /// <summary>
    ///     The Discord error code.
    /// </summary>
    public DiscordErrorCodes ErrorCode { get; set; }

    /// <summary>
    ///     Empty constructor.
    /// </summary>
    private DiscordException() { }

    /// <summary>
    ///     Constructor with error code.
    /// </summary>
    /// <param name="errorCode"></param>
    public DiscordException(DiscordErrorCodes errorCode)
    {
        ErrorCode = errorCode;
    }
}
