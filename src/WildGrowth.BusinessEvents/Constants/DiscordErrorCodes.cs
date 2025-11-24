namespace WildGrowth.Constants;

/// <summary>
///     Discord related error codes.
/// </summary>
public enum DiscordErrorCodes
{
    // 400 Bad Request Errors
    InvalidArgument = 400000,

    // 404 Not Found Errors
    NotFound = 404000,
    GuildNotFound,
    SharedCodeNotFound,
    ServerNotFound,

    // 401 Unauthorized Errors
    UnauthorizedAccess = 401000,

    // 403 Forbidden Errors
    ForbiddenAccess = 403000,

    // 409 Conflict Errors
    ServerRegistrationConflict = 409001,

    // 422 Unprocessable Entity Errors
    UnprocessableEntity = 422000,
    ChannelRegistrationUnprocessable,

    // 500 Internal Server Errors
    InternalServerError = 500000
}
