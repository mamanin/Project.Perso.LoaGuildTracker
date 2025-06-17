using Microsoft.Extensions.Logging;
using WildGrowth.Core.Mediator.Configurations;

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
    /// <param name="type"></param>
    void LogPublished(Type type);
}

/// <summary>
///     Service for logging messages related to the processing of requests and notifications.
/// </summary>
public class LoggerService : ILoggerService
{
    private readonly ILogger<LoggerService> _logger;
    private readonly LoggerConfiguration _configuration;

    private const string StartingMessage = "[{DateTime:yyyy-MM-dd HH:mm:ss}] Starting to process '{Message}'";
    private const string SuccessMessage = "[{DateTime:yyyy-MM-dd HH:mm:ss}] Successfully processed '{Message}'";
    private const string PublishedMessage = "[{DateTime:yyyy-MM-dd HH:mm:ss}] Published notification '{Message}'";

    private const string ErrorMessage =
        "[{DateTime:yyyy-MM-dd HH:mm:ss}] Error processing '{Message}', with error message: '{ExceptionMessage}'";

    public LoggerService(ILogger<LoggerService> logger, LoggerConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    /// <inheritdoc />
    public void LogStarting<T>() where T : notnull
        => LogIfEnabled(() => _logger.Log(_configuration.StatingLogLevel, StartingMessage, DateTime.Now, typeof(T)));

    /// <inheritdoc />
    public void LogSuccess<T>()
        => LogIfEnabled(() => _logger.Log(_configuration.SuccessLogLevel, SuccessMessage, DateTime.Now, typeof(T)));

    /// <inheritdoc />
    public void LogError<T>(Exception exception)
        => LogIfEnabled(() =>
            _logger.Log(_configuration.ErrorLogLevel, ErrorMessage, DateTime.Now, typeof(T), exception.Message));

    /// <inheritdoc />
    public void LogPublished(Type type)
        => LogIfEnabled(() =>
            _logger.Log(_configuration.PublishingLogLevel, PublishedMessage, DateTime.Now, type.FullName ?? type.Name));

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
