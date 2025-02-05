namespace WildGrowth.Extensions;

/// <summary>
///     Use of the logger message to create reusable log message templates.
///     https://docs.microsoft.com/en-us/aspnet/core/fundamentals/logging/loggermessage
///     Source generator for message: https://learn.microsoft.com/en-us/dotnet/core/extensions/logger-message-generator
///     <remarks>In this layer logs should be formatted as follows {LogLevel}{Project}{XXX} with th two last digit representing the log id</remarks>
///     <remarks>
///     LogLevels:
///         - Trace: 0
///         - Debug: 1
///         - Information: 2
///         - Warning: 3
///         - Error: 4
///         - Critical: 5
///         - None: 6
///     </remarks>
///     <remarks>
///     Projects:
///         - Domain: 01
///         - Infrastructure: 02
///         - Application: 03
///         - BusinessEvents: 03
///         - AccessManagement: 05
///         - Configuration: 06
///         - Api: 07
///     </remarks>
/// </summary>
public static partial class LoggerExtension
{
    [LoggerMessage(
        207001,
        LogLevel.Information,
        "The application is starting.",
        EventName = nameof(InfoApplicationStarting)
    )]
    public static partial void InfoApplicationStarting(this ILogger logger);

    [LoggerMessage(
        207002,
        LogLevel.Information,
        "The application configuration is done.",
        EventName = nameof(InfoApplicationConfigurationDone)
    )]
    public static partial void InfoApplicationConfigurationDone(this ILogger logger);

    [LoggerMessage(
        207003,
        LogLevel.Information,
        "The application is ready to serve requests.",
        EventName = nameof(InfoApplicationReady)
    )]
    public static partial void InfoApplicationReady(this ILogger logger);
}
