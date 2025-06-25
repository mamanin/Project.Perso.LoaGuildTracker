using Microsoft.Extensions.Logging;
using WildGrowth.Core.Mediator.Configurations;
using WildGrowth.Core.Mediator.Extensions;

namespace WildGrowth.Core.Mediator.Services;

/// <summary>
///     Interface for a logger service that provides methods to log messages.
/// </summary>
public interface ILoggerService
{
    /// <summary>
    ///     Logs the start of processing a message.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    void LogStarting<T>() where T : notnull;

    /// <summary>
    ///     Logs the successful processing of a message.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    void LogSuccess<T>();

    /// <summary>
    ///     Logs an error that occurred while processing a message.
    /// </summary>
    /// <param name="exception"></param>
    /// <typeparam name="T"></typeparam>
    void LogError<T>(Exception exception);

    /// <summary>
    ///     Logs that a notification has been published.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    void LogPublishing<T>();
}

/// <summary>
///     Service for logging messages related to the processing of requests and notifications.
/// </summary>
public class LoggerService : ILoggerService
{
    private readonly ILogger<LoggerService> _logger;
    private readonly LoggerConfiguration _configuration;

    public LoggerService(ILogger<LoggerService> logger, LoggerConfiguration configuration)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
    }

    /// <inheritdoc />
    public void LogStarting<T>() where T : notnull
        => LogIfEnabled(() => _logger.LogProcessingMessageStarting(_configuration.StatingLogLevel, DateTime.Now, typeof(T)));

    /// <inheritdoc />
    public void LogSuccess<T>()
        => LogIfEnabled(() => _logger.LogProcessingMessageEnded(_configuration.SuccessLogLevel, DateTime.Now, typeof(T)));

    /// <inheritdoc />
    public void LogError<T>(Exception exception)
        => LogIfEnabled(() => _logger.LogProcessingMessageFailed(_configuration.ErrorLogLevel, DateTime.Now, typeof(T), exception.Message));

    /// <inheritdoc />
    public void LogPublishing<T>()
        => LogIfEnabled(() => _logger.LogPublishingMessage(_configuration.PublishingLogLevel, DateTime.Now, typeof(T)));

    /// <summary>
    ///     Logs a message if logging is enabled in the <see cref="LoggerConfiguration"/>.
    /// </summary>
    /// <param name="action"></param>
    private void LogIfEnabled(Action action)
    {
        if (!_configuration.IsEnabled)
            return;

        action();
    }
}
