namespace WildGrowth.Constants;

/// <summary>
///     Discord related error codes.
/// </summary>
public enum DiscordErrorCodes
{
    // 400 Bad Request Errors
    InvalidArgument = 400000,

    // 404 Not Found Errors
    GuildNotFound = 404001,
    SharedCodeNotFound = 404002,

    // 500 Internal Server Errors
    InternalServerError = 500000
}
