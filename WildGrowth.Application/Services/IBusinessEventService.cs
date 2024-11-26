using WildGrowth.BusinessEvents.BusinessEvents;

namespace WildGrowth.Application.Services;

/// <summary>
///     Service to handle business events
/// </summary>
public interface IBusinessEventService
{
    /// <summary>
    ///     Publish the business event
    /// </summary>
    /// <param name="transactionId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task PublishAsync(Guid transactionId, CancellationToken cancellationToken);

    /// <summary>
    ///     Enqueue the business event
    /// </summary>
    /// <param name="integrationEvent"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="TBusinessEvent"></typeparam>
    /// <returns></returns>
    Task EnqueueAsync<TBusinessEvent>(TBusinessEvent integrationEvent, CancellationToken cancellationToken) 
        where TBusinessEvent : BusinessEvent;
}