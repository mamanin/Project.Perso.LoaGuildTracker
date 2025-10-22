using WildGrowth.BusinessEvents.Abstractions;
using WildGrowth.BusinessEvents.Payloads;
using WildGrowth.Constants;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.BusinessEvents;

/// <summary>
///     Event that is published when a <see cref="Character"/> is removed from a <see cref="Guild"/>
/// </summary>
public class GuildCharacterRegistrationRemovedBusinessEvent : BusinessEvent
{
    /// <inheritdoc />
    public override string EventName => EventNames.GuildCharacterRegistrationRemoved;

    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public required Guid UserId { get; set; }

    /// <summary>
    ///     Updated tracker item.
    /// </summary>
    public required CharacterDetailsPayload Character { get; set; }
}
