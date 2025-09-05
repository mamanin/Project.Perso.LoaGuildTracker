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
///         the log unique id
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
///             <item>
///                 <description>Core: 07</description>
///             </item>
///         </list>
///     </para>
/// </remarks>
public static partial class LoggerExtensions
{
    [LoggerMessage(
        202001,
        LogLevel.Information,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Publishing business event: '{eventName}'",
        EventName = nameof(InfoPublishingBusinessEvent)
    )]
    public static partial void InfoPublishingBusinessEvent(this ILogger logger, DateTime dateTime, string eventName);

    [LoggerMessage(
        202002,
        LogLevel.Information,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Starting transactional outbox for message type: '{messageType}'",
        EventName = nameof(InfoTransactionalOutboxStarting)
    )]
    public static partial void InfoTransactionalOutboxStarting(this ILogger logger, DateTime dateTime, string messageType);

    [LoggerMessage(
        202003,
        LogLevel.Information,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Starting processing queue message '{messageType}' with id '{messageId}' in listener service '{listenerServiceName}'",
        EventName = nameof(InfoProcessingQueueMessageStarting)
    )]
    public static partial void InfoProcessingQueueMessageStarting(this ILogger logger, DateTime dateTime, string listenerServiceName, string messageType, string? messageId);

    [LoggerMessage(
        202004,
        LogLevel.Information,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Ended processing queue message '{messageType}' with id '{messageId}' in listener service '{listenerServiceName}'",
        EventName = nameof(InfoProcessingQueueMessageEnded)
    )]
    public static partial void InfoProcessingQueueMessageEnded(this ILogger logger, DateTime dateTime, string listenerServiceName, string messageType, string? messageId);

    [LoggerMessage(
        202005,
        LogLevel.Information,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Job {JobName} is starting",
        EventName = nameof(InfoJobStarting)
    )]
    public static partial void InfoJobStarting(this ILogger logger, DateTime dateTime, string jobName);

    [LoggerMessage(
        202006,
        LogLevel.Information,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Job {JobName} has ended successfully",
        EventName = nameof(InfoJobEnded)
    )]
    public static partial void InfoJobEnded(this ILogger logger, DateTime dateTime, string jobName);

    [LoggerMessage(
        202007,
        LogLevel.Information,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Background service {BackgroundServiceName} is starting",
        EventName = nameof(InfoBackgroundServiceStarting)
    )]
    public static partial void InfoBackgroundServiceStarting(this ILogger logger, DateTime dateTime, string backgroundServiceName);

    [LoggerMessage(
        202008,
        LogLevel.Information,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Background service {BackgroundServiceName} has ended successfully",
        EventName = nameof(InfoBackgroundServiceEnded)
    )]
    public static partial void InfoBackgroundServiceEnded(this ILogger logger, DateTime dateTime, string backgroundServiceName);

    [LoggerMessage(
        402001,
        LogLevel.Error,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Error processing queue message '{messageType}' in listener service '{listenerServiceName}'",
        EventName = nameof(ErrorProcessingQueueMessageFailed)
    )]
    public static partial void ErrorProcessingQueueMessageFailed(
        this ILogger logger,
        DateTime dateTime,
        string listenerServiceName,
        string messageType,
        Exception exception);

    [LoggerMessage(
        402002,
        LogLevel.Error,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Error occurred while executing job {JobName}: {ErrorMessage}",
        EventName = nameof(ErrorJobFailed)
    )]
    public static partial void ErrorJobFailed(this ILogger logger, DateTime dateTime, string jobName, string errorMessage);

    [LoggerMessage(
        402003,
        LogLevel.Error,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Error occurred while executing background service {BackgroundServiceName}: {ErrorMessage}",
        EventName = nameof(ErrorBackgroundServiceFailed)
    )]
    public static partial void ErrorBackgroundServiceFailed(this ILogger logger, DateTime dateTime, string backgroundServiceName, string errorMessage);
}
