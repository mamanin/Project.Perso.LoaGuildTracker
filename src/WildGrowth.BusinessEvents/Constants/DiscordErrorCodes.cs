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
    ServerNotFound = 404003,

    // 401 Unauthorized Errors
    UnauthorizedAccess = 401000,

    // 403 Forbidden Errors
    ForbiddenAccess = 403000,

    // 500 Internal Server Errors
    InternalServerError = 500000
}
