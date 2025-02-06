using Microsoft.Extensions.Logging;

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
        102001,
        LogLevel.Debug,
        "Saving changes to database.",
        EventName = nameof(DebugSavingChanges)
    )]
    public static partial void DebugSavingChanges(this ILogger logger);

    [LoggerMessage(
        102002,
        LogLevel.Debug,
        "Publishing domain events.",
        EventName = nameof(DebugPublishingDomainEvents)
    )]
    public static partial void DebugPublishingDomainEvents(this ILogger logger);

    [LoggerMessage(
        202001,
        LogLevel.Information,
        "Publishing domain event: {eventName}.",
        EventName = nameof(InfoPublishingDomainEvent)
    )]
    public static partial void InfoPublishingDomainEvent(this ILogger logger, string eventName);

    [LoggerMessage(
        202002,
        LogLevel.Information,
        "Publishing business event: {eventName}.",
        EventName = nameof(InfoPublishingBusinessEvent)
    )]
    public static partial void InfoPublishingBusinessEvent(this ILogger logger, string eventName);
}
