namespace WildGrowth.Constants;

/// <summary>
///     Discord related error codes.
/// </summary>
public enum DiscordErrorCodes
{
    // 400 Bad Request Errors
    InvalidArgument = 400001,
    InvalidSharedCode = 400002,

    // 404 Not Found Errors
    GuildNotFound = 404001,

    // 500 Internal Server Errors
    InternalServerError = 500000
}
