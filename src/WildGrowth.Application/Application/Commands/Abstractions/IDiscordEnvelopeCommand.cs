using WildGrowth.Application.Behaviors;
using WildGrowth.BusinessEvents.Objects;

namespace WildGrowth.Application.Commands.Abstractions;

/// <summary>
///     Commands interface for discord-related queue messages.
/// </summary>
/// <typeparam name="TResult"></typeparam>
/// <remarks>
///     Command received from a queue message.
///     Behaved by the <see cref="DiscordEnvelopeBehavior{TCommand, TResult}"/>.
/// </remarks>
public interface IDiscordEnvelopeCommand<out TResult> : IQueueMessageCommand<TResult>
    where TResult : DiscordResult
{
    /// <summary>
    ///     Discord metadata for routing the event.
    /// </summary>
    DiscordMetadata DiscordMetadata { get; init; }

    /// <summary>
    ///     Metadata about the user who triggered the event.
    /// </summary>
    UserMetadata UserMetadata { get; init; }
}
