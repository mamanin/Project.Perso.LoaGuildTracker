using WildGrowth.BusinessEvents.Abstractions;
using WildGrowth.BusinessEvents.Objects;
using WildGrowth.Constants;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.BusinessEvents;

/// <summary>
///     Event that is published when a <see cref="Character" /> is registered to a <see cref="Guild" />
/// </summary>
public class GuildCharacterRegistrationCreatedBusinessEvent : BusinessEvent
{
    /// <inheritdoc />
    public override string EventName { get; protected set; } = EventNames.GuildCharacterRegistrationCreated;

    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public required Guid UserId { get; set; }

    /// <summary>
    ///     Updated tracker item.
    /// </summary>
    public required CharacterDetailsPayload Character { get; set; }
}
