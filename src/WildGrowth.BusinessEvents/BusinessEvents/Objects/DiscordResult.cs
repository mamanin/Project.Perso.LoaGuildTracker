using WildGrowth.BusinessEvents.Payloads;
using WildGrowth.BusinessEvents.Payloads.Abstractions;
using WildGrowth.Constants;

namespace WildGrowth.BusinessEvents.Objects;

/// <summary>
///     Response wrapper for Discord events.
/// </summary>
/// <remarks>
///     This response wrapper is used to standardize the format of responses sent back to Discord.
///     Using the <see cref="DiscordEnvelopeBusinessEvent"/>.
/// </remarks>
public class DiscordResult
{
    /// <summary>
    ///     The name of the event.
    /// </summary>
    public required string EventName { get; init; }

    /// <summary>
    ///     The data of the response.
    /// </summary>
    /// <remarks>
    ///     Only present if the operation resulted in success.
    /// </remarks>
    public required DiscordResultPayload Payload { get; init; }

    /// <summary>
    ///     Private constructor.
    /// </summary>
    private DiscordResult() { }

    /// <summary>
    ///     Creates a successful <see cref="DiscordResult"/> instance.
    /// </summary>
    /// <param name="eventName"></param>
    /// <param name="payload"></param>
    /// <returns></returns>
    public static DiscordResult Success(string eventName, DiscordResultPayload payload)
        => new()
        {
            EventName = eventName,
            Payload = payload
        };

    /// <summary>
    ///     Creates a failed <see cref="DiscordResult"/> instance.
    /// </summary>
    /// <param name="code"></param>
    /// <returns></returns>
    public static DiscordResult Failure(DiscordErrorCodes code)
        => new()
        {
            EventName = EventNames.Error,
            Payload = new DiscordErrorPayload
            {
                ErrorCode = code
            }
        };
}
