using Microsoft.Extensions.Logging;

namespace WildGrowth.Infrastructure.Extensions;

/// <summary>
///     Use of the logger message to create reusable log message templates.
///     https://docs.microsoft.com/en-us/aspnet/core/fundamentals/logging/loggermessage
///     Source generator for message : https://learn.microsoft.com/en-us/dotnet/core/extensions/logger-message-generator
///     <remarks>In this layer logs should be formatted as follows {LogLevel}063{XX} with th two last digit representing the log id</remarks>
/// </summary>
public static partial class LoggerExtension
{
    [LoggerMessage(
        101300,
        LogLevel.Debug,
        "Saving changes to database.",
        EventName = nameof(DebugSavingChanges)
    )]
    public static partial void DebugSavingChanges(this ILogger logger);

    [LoggerMessage(
        101301,
        LogLevel.Debug,
        "Publishing domain events.",
        EventName = nameof(DebugPublishingDomainEvents)
    )]
    public static partial void DebugPublishingDomainEvents(this ILogger logger);
}
