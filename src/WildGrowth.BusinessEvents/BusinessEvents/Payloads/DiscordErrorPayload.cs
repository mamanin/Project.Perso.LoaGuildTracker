using WildGrowth.BusinessEvents.Payloads.Abstractions;
using WildGrowth.Constants;

namespace WildGrowth.BusinessEvents.Payloads;

/// <summary>
///     Payload representing a Discord error.
/// </summary>
public class DiscordErrorPayload : DiscordResultPayload
{
    /// <summary>
    ///     Error code representing the Discord error.
    /// </summary>
    public required DiscordErrorCodes ErrorCode { get; set; }
}
