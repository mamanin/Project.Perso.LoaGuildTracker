using WildGrowth.BusinessEvents.Abstractions;
using WildGrowth.BusinessEvents.Objects;
using WildGrowth.BusinessEvents.Payloads;
using WildGrowth.BusinessEvents.Payloads.Abstractions;
using WildGrowth.Constants;

namespace WildGrowth.BusinessEvents;

/// <summary>
///     Envelope business event for Discord-related events.
/// </summary>
public class DiscordEnvelopeBusinessEvent : NotificationEvent
{
    /// <inheritdoc />
    public override string EventName => _eventName ?? throw new ArgumentNullException(nameof(_eventName));

    /// <summary>
    ///     Shadow property to hold the event name.
    /// </summary>
    private string? _eventName { get; init; }

    /// <summary>
    ///     Discord metadata for routing the event.
    /// </summary>
    public required DiscordMetadata DiscordMetadata { get; init; }

    /// <summary>
    ///     Metadata about the user who triggered the event.
    /// </summary>
    public required UserMetadata UserMetadata { get; init; }

    /// <summary>
    ///     The payload of the event.
    /// </summary>
    /// <remarks>
    ///     Only present if the operation was successful.
    /// </remarks>
    public required DiscordResultPayload Payload { get; init; }

    /// <summary>
    ///     Creates a new <see cref="DiscordEnvelopeBusinessEvent"/> from the given metadata and payload.
    /// </summary>
    /// <param name="discordMetadata"></param>
    /// <param name="userMetadata"></param>
    /// <param name="payload"></param>
    /// <returns>
    ///     A new instance of <see cref="DiscordEnvelopeBusinessEvent"/>.
    ///     It can be either a success or error event based on the provided payload.
    /// </returns>
    public static DiscordEnvelopeBusinessEvent Create(
        DiscordMetadata discordMetadata,
        UserMetadata userMetadata,
        DiscordResult payload)
        => new()
        {
            _eventName = payload.EventName,
            DiscordMetadata = discordMetadata,
            UserMetadata = userMetadata,
            Payload = payload.Payload
        };

    /// <summary>
    ///     Creates a new <see cref="DiscordEnvelopeBusinessEvent"/> from the given metadata and error code.
    /// </summary>
    /// <param name="discordMetadata"></param>
    /// <param name="userMetadata"></param>
    /// <param name="errorCode"></param>
    /// <returns></returns>
    public static DiscordEnvelopeBusinessEvent CreateFromErrorCode(
        DiscordMetadata discordMetadata,
        UserMetadata userMetadata,
        DiscordErrorCodes errorCode = DiscordErrorCodes.InternalServerError)
        => new()
        {
            _eventName = EventNames.Error,
            DiscordMetadata = discordMetadata,
            UserMetadata = userMetadata,
            Payload = new DiscordErrorPayload
            {
                ErrorCode = errorCode
            }
        };
}
