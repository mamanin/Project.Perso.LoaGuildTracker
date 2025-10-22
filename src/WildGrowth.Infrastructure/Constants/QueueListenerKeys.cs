using WildGrowth.Services.Abstractions;

namespace WildGrowth.Constants;

/// <summary>
///     Constants for <see cref="QueueSenderService"/> services
/// </summary>
public static class QueueListenerKeys
{
    public const string ResetCharacterTrackerQueueListener = nameof(ResetCharacterTrackerQueueListener);
    public const string EventCommandQueueListener = nameof(EventCommandQueueListener);
}
