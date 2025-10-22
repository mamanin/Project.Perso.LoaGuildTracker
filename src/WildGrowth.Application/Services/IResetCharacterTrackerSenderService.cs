using WildGrowth.BusinessEvents;
using WildGrowth.BusinessEvents.Abstractions;

namespace WildGrowth.Services;

/// <summary>
///     Service for sending <see cref="BusinessEvent"/>s to the character tracker reset queue.
/// </summary>
public interface IResetCharacterTrackerSenderService
{
    /// <summary>
    ///     Sends <see cref="ResetCharacterTrackerBusinessEvent"/>s to the character tracker reset queue.
    /// </summary>
    /// <param name="messages"></param>
    /// <param name="numberPerBatch">Number of items to add in the delayed batch. Default is 1, meaning no batching.</param>
    /// <param name="batchDelay">Delay in seconds before the message is sent to the queue. Default is 0, meaning no delay.</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task SendMessagesAsync(
        IEnumerable<ResetCharacterTrackerBusinessEvent> messages,
        int numberPerBatch = 1,
        int batchDelay = 0,
        CancellationToken cancellationToken = default);
}
