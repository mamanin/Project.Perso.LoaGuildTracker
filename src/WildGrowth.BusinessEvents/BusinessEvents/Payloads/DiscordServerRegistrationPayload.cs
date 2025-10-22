using WildGrowth.BusinessEvents.Payloads.Abstractions;

namespace WildGrowth.BusinessEvents.Payloads;

/// <summary>
///     Result of registering a server.
/// </summary>
public class DiscordServerRegistrationPayload : DiscordResultPayload
{
    public required string GuildName { get; init; }
}
