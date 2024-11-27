namespace WildGrowth.Infrastructure.Persistence.Internal;

/// <summary>
///     Represents a business event log
/// </summary>
public enum IntegrationEventLogState
{
    Standby = 0,
    Progress = 1,
    Published = 2,
    Failed = 3
}

/// <summary>
///     Represents a business event log
/// </summary>
public class BusinessEventLog
{
    public BusinessEventLog(
        Guid eventId,
        DateTimeOffset creationTime,
        string eventName,
        string content,
        Guid transactionId
    )
    {
        EventId = eventId;
        CreationTime = creationTime;
        EventName = eventName;
        Content = content;
        State = IntegrationEventLogState.Standby;
        TimesSent = 0;
        TransactionId = transactionId;
    }

    public Guid EventId { get; private set; }
    public string EventName { get; private set; }

    public IntegrationEventLogState State { get; set; }
    public int TimesSent { get; set; }
    public DateTimeOffset CreationTime { get; private set; }
    public string Content { get; private set; }
    public Guid TransactionId { get; private set; }

    public void MarkEventAsPublished()
    {
        State = IntegrationEventLogState.Published;
    }

    public void MarkEventAsInProgress()
    {
        State = IntegrationEventLogState.Progress;
    }

    public void MarkEventAsFailed()
    {
        State = IntegrationEventLogState.Failed;
    }
}