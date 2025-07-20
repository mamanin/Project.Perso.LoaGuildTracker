using WildGrowth.BusinessEvents.Abstractions;

namespace WildGrowth.Services;

/// <summary>
///     Service for sending <see cref="BusinessEvent"/>s to a queue.
/// </summary>
public interface IResetCharacterTrackerQueueSenderService
{
    /// <summary>
    ///     Sends <see cref="BusinessEvent"/>s to the queue.
    /// </summary>
    /// <param name="messages"></param>
    /// <param name="numberPerBatch">Number of items to add in the delayed batch. Default is 1, meaning no batching.</param>
    /// <param name="batchDelay">Delay in seconds before the message is sent to the queue. Default is 0, meaning no delay.</param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    Task SendMessagesAsync<T>(IEnumerable<T> messages, int numberPerBatch = 1, int batchDelay = 0, CancellationToken cancellationToken = default)
        where T : BusinessEvent;
}
