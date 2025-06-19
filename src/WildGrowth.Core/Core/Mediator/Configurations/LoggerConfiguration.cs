using Microsoft.Extensions.Logging;

namespace WildGrowth.Core.Mediator.Configurations;

/// <summary>
///     Configuration for the logger used in the mediator.
/// </summary>
public sealed class LoggerConfiguration
{
    /// <summary>
    ///     Indicates whether the logger is enabled or not.
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    ///     The default log level for the logger.
    /// </summary>
    public LogLevel DefaultLogLevel { get; set; } = LogLevel.Information;

    /// <summary>
    ///     The log level used when a <see cref="IRequest{TResult}"/> is starting to be handled.
    /// </summary>
    public LogLevel StatingLogLevel
    {
        get => _statingLogLevel ?? DefaultLogLevel;
        set => _statingLogLevel = value;
    }

    /// <summary>
    ///     Shadow property for <see cref="StatingLogLevel"/>.
    /// </summary>
    private LogLevel? _statingLogLevel;

    /// <summary>
    ///     The log level used when a <see cref="IRequest{TResult}"/> is successfully handled.
    /// </summary>
    public LogLevel SuccessLogLevel
    {
        get => _successLogLevel ?? DefaultLogLevel;
        set => _successLogLevel = value;
    }

    /// <summary>
    ///     Shadow property for <see cref="SuccessLogLevel"/>.
    /// </summary>
    private LogLevel? _successLogLevel;

    /// <summary>
    ///     The log level used when an error occurs while handling a <see cref="IRequest{TResult}"/>.
    /// </summary>
    public LogLevel ErrorLogLevel
    {
        get => _errorLogLevel ?? DefaultLogLevel;
        set => _errorLogLevel = value;
    }

    /// <summary>
    ///     Shadow property for <see cref="ErrorLogLevel"/>.
    /// </summary>
    private LogLevel? _errorLogLevel;

    /// <summary>
    ///     The log level used when a <see cref="INotification"/> is published.
    /// </summary>
    public LogLevel PublishingLogLevel
    {
        get => _publishingLogLevel ?? DefaultLogLevel;
        set => _publishingLogLevel = value;
    }

    /// <summary>
    ///     Shadow property for <see cref="PublishingLogLevel"/>.
    /// </summary>
    private LogLevel? _publishingLogLevel;
}
