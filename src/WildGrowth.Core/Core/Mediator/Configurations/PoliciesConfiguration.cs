using Microsoft.Extensions.Logging;

namespace WildGrowth.Core.Mediator.Configurations;

/// <summary>
///     Policies configuration for the mediator.
/// </summary>
public sealed class PoliciesConfiguration
{
    /// <summary>
    ///     Indicates whether logging is enabled for the mediator policies.
    /// </summary>
    public bool IsLoggingEnabled => LoggerConfiguration.IsEnabled;

    /// <summary>
    ///     Represents the configuration for logging.
    /// </summary>
    public LoggerConfiguration LoggerConfiguration { get; } = new();

    /// <summary>
    ///     Enables logging for the mediator policies with a default log level.
    /// </summary>
    /// <param name="default"></param>
    /// <returns></returns>
    public PoliciesConfiguration EnableLogging(LogLevel @default = LogLevel.Information)
    {
        LoggerConfiguration.IsEnabled = true;
        LoggerConfiguration.DefaultLogLevel = @default;
        return this;
    }

    /// <summary>
    ///     Configures the starting log level for the mediator policies.
    /// </summary>
    /// <param name="logLevel"></param>
    /// <returns></returns>
    /// <remarks>
    ///     <see cref="EnableLogging"/> must be called before this method to enable logging.
    /// </remarks>
    public PoliciesConfiguration ConfigureStartingLog(LogLevel logLevel)
    {
        LoggerConfiguration.StatingLogLevel = logLevel;
        return this;
    }

    /// <summary>
    ///     Configures the success log level for the mediator policies.
    /// </summary>
    /// <param name="logLevel"></param>
    /// <returns></returns>
    /// <remarks>
    ///     <see cref="EnableLogging"/> must be called before this method to enable logging.
    /// </remarks>
    public PoliciesConfiguration ConfigureSuccessLog(LogLevel logLevel)
    {
        LoggerConfiguration.SuccessLogLevel = logLevel;
        return this;
    }

    /// <summary>
    ///     Configures the error log level for the mediator policies.
    /// </summary>
    /// <param name="logLevel"></param>
    /// <returns></returns>
    /// <remarks>
    ///     <see cref="EnableLogging"/> must be called before this method to enable logging.
    /// </remarks>
    public PoliciesConfiguration ConfigureErrorLog(LogLevel logLevel)
    {
        LoggerConfiguration.ErrorLogLevel = logLevel;
        return this;
    }

    /// <summary>
    ///     Configures the publishing log level for the mediator policies.
    /// </summary>
    /// <param name="logLevel"></param>
    /// <returns></returns>
    /// <remarks>
    ///     <see cref="EnableLogging"/> must be called before this method to enable logging.
    /// </remarks>
    public PoliciesConfiguration ConfigurePublishingLog(LogLevel logLevel)
    {
        LoggerConfiguration.PublishingLogLevel = logLevel;
        return this;
    }
}
