using Microsoft.Extensions.Logging;

namespace WildGrowth.Core.Mediator.Extensions;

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
        EventId = 607001,
        Message = "[{DateTime:yyyy-MM-dd HH:mm:ss}] Message processing '{MessageType}' is starting",
        EventName = nameof(LogProcessingMessageStarting)
    )]
    public static partial void LogProcessingMessageStarting(this ILogger logger, LogLevel logLevel, DateTime dateTime, Type messageType);

    [LoggerMessage(
        EventId = 607002,
        Message = "[{DateTime:yyyy-MM-dd HH:mm:ss}] Message '{MessageType}' processing ended",
        EventName = nameof(LogProcessingMessageEnded)
    )]
    public static partial void LogProcessingMessageEnded(this ILogger logger, LogLevel logLevel, DateTime dateTime, Type messageType);

    [LoggerMessage(
        EventId = 607003,
        Message = "[{DateTime:yyyy-MM-dd HH:mm:ss}] Error occurred while processing '{MessageType}': '{ErrorMessage}'",
        EventName = nameof(LogProcessingMessageFailed)
    )]
    public static partial void LogProcessingMessageFailed(this ILogger logger, LogLevel logLevel, DateTime dateTime, Type messageType, string errorMessage);

    [LoggerMessage(
        EventId = 607004,
        Message = "[{DateTime:yyyy-MM-dd HH:mm:ss}] Message '{MessageType}' is being published",
        EventName = nameof(LogPublishingMessage)
    )]
    public static partial void LogPublishingMessage(this ILogger logger, LogLevel logLevel, DateTime dateTime, Type messageType);
}
