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
        "Enqueuing integration event \"{IntegrationEventName}\" with identifier \"{IntegrationEventId}\".",
        EventName = nameof(DebugEnqueuingBusinessEvent)
    )]
    public static partial void DebugEnqueuingBusinessEvent(
        this ILogger logger,
        string integrationEventName,
        Guid integrationEventId
    );

    [LoggerMessage(
        101302,
        LogLevel.Debug,
        "Publishing integration event \"{IntegrationEventName}\" with identifier \"{IntegrationEventId}\".",
        EventName = nameof(DebugPublishingBusinessEvent)
    )]
    public static partial void DebugPublishingBusinessEvent(
        this ILogger logger,
        string integrationEventName,
        Guid integrationEventId
    );

    [LoggerMessage(
        101303,
        LogLevel.Debug,
        "Begin transaction with identifier \"{TransactionIdentifier}\" to handle command \"{CommandName}\".",
        EventName = nameof(DebugBeginTransaction)
    )]
    public static partial void DebugBeginTransaction(
        this ILogger logger,
        Guid transactionIdentifier,
        string commandName);

    [LoggerMessage(
        101304,
        LogLevel.Debug,
        "Commit transaction with identifier \"{TransactionIdentifier}\" to handle command \"{CommandName}\".",
        EventName = nameof(DebugCommitTransaction)
    )]
    public static partial void DebugCommitTransaction(
        this ILogger logger,
        Guid transactionIdentifier,
        string commandName);

    [LoggerMessage(
        101305,
        LogLevel.Debug,
        "Rollback transaction with identifier \"{TransactionIdentifier}\" to handle command \"{CommandName}\".",
        EventName = nameof(DebugRollbackTransaction)
    )]
    public static partial void DebugRollbackTransaction(
        this ILogger logger,
        Guid transactionIdentifier,
        string commandName);

    [LoggerMessage(
        301300,
        LogLevel.Warning,
        "Unable to rollback due to missing active transaction.",
        EventName = nameof(WarningUnableToRollbackTransactionMissing)
    )]
    public static partial void WarningUnableToRollbackTransactionMissing(this ILogger logger);

    [LoggerMessage(
        401300,
        LogLevel.Error,
        "Error publishing integration event \"{IntegrationEventName}\" with identifier \"{IntegrationEventId}\".",
        EventName = nameof(ErrorPublishingIntegrationEvent)
    )]
    public static partial void ErrorPublishingIntegrationEvent(
        this ILogger logger,
        string integrationEventName,
        Guid integrationEventId,
        Exception exception
    );
}
