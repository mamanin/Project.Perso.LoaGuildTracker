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
public static partial class LoggerExtension
{
    [LoggerMessage(
        206001,
        LogLevel.Information,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] The application is starting",
        EventName = nameof(InfoApplicationStarting)
    )]
    public static partial void InfoApplicationStarting(this ILogger logger, DateTime dateTime);

    [LoggerMessage(
        206002,
        LogLevel.Information,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] The application configuration is done",
        EventName = nameof(InfoApplicationConfigurationDone)
    )]
    public static partial void InfoApplicationConfigurationDone(this ILogger logger, DateTime dateTime);

    [LoggerMessage(
        206003,
        LogLevel.Information,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] The application is ready to serve requests",
        EventName = nameof(InfoApplicationReady)
    )]
    public static partial void InfoApplicationReady(this ILogger logger, DateTime dateTime);

    [LoggerMessage(
        206004,
        LogLevel.Information,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Starting weekly tracker reset job",
        EventName = nameof(InfoWeeklyTrackerResetJobStarting)
    )]
    public static partial void InfoWeeklyTrackerResetJobStarting(this ILogger logger, DateTime dateTime);

    [LoggerMessage(
        206005,
        LogLevel.Information,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Weekly tracker reset job ended",
        EventName = nameof(InfoWeeklyTrackerResetJobEnded)
    )]
    public static partial void InfoWeeklyTrackerResetJobEnded(this ILogger logger, DateTime dateTime);

    [LoggerMessage(
        406001,
        LogLevel.Error,
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Error occurred during weekly tracker reset job, with error message : {ErrorMessage}",
        EventName = nameof(ErrorWeeklyTrackerResetJobFailed)
    )]
    public static partial void ErrorWeeklyTrackerResetJobFailed(this ILogger logger, DateTime dateTime, string errorMessage);
}
