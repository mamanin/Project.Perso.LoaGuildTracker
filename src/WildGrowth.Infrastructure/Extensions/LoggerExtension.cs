using Microsoft.Extensions.Logging;

namespace WildGrowth.Extensions;

/// <summary>
///     Use of the logger message to create reusable log message templates.
///     https://docs.microsoft.com/en-us/aspnet/core/fundamentals/logging/loggermessage
///     Source generator for message: https://learn.microsoft.com/en-us/dotnet/core/extensions/logger-message-generator
/// </summary>
/// <remarks>
///     <para>
///         In this layer logs should be formatted as follows {LogLevel}{Project}{XXX} with th two last digit representing
///         the log id
///     </para>
///     <para>
///         LogLevels:
///         <list type="bullet">
///             <item>
///                 <description>Trace: 0</description>
///             </item>
///             <item>
///                 <description>Debug: 1</description>
///             </item>
///             <item>
///                 <description>Information: 2</description>
///             </item>
///             <item>
///                 <description>Warning: 3</description>
///             </item>
///             <item>
///                 <description>Error: 4</description>
///             </item>
///             <item>
///                 <description>Critical: 5</description>
///             </item>
///             <item>
///                 <description>None: 6</description>
///             </item>
///         </list>
///     </para>
///     <para>
///         Projects:
///         <list type="bullet">
///             <item>
///                 <description>Domain: 01</description>
///             </item>
///             <item>
///                 <description>Infrastructure: 02</description>
///             </item>
///             <item>
///                 <description>Application: 03</description>
///             </item>
///             <item>
///                 <description>BusinessEvents: 04</description>
///             </item>
///             <item>
///                 <description>AccessManagement: 05</description>
///             </item>
///             <item>
///                 <description>Api: 06</description>
///             </item>
///         </list>
///     </para>
/// </remarks>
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
        102003,
        LogLevel.Debug,
        "Starting transaction outboxing.",
        EventName = nameof(DebugStartingTransaction)
    )]
    public static partial void DebugStartingTransaction(this ILogger logger);

    [LoggerMessage(
        102004,
        LogLevel.Debug,
        "Outboxing transaction completed.",
        EventName = nameof(DebugTransactionCompleted)
    )]
    public static partial void DebugTransactionCompleted(this ILogger logger);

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
