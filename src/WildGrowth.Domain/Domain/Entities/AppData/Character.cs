using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData.Objects;
using WildGrowth.Domain.Events;
using WildGrowth.Domain.Utils;

namespace WildGrowth.Domain.Entities.AppData;

/// <summary>
///     The character entity.
/// </summary>
public record Character : DocumentEntity
{
    // EF Private constructor.
    private Character() { }

    /// <inheritdoc />
    public override DocumentType DocumentType { get; protected init; } = DocumentType.CharacterDocument;

    /// <summary>
    ///     Identifier of the character.
    /// </summary>
    public Guid CharacterId
    {
        get => DocumentId;
        init => DocumentId = value;
    }

    /// <summary>
    ///     Name of the character.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     The identifier of the owner of the character.
    /// </summary>
    public required Guid OwnerId { get; init; }

    /// <summary>
    ///     Class type of the character.
    /// </summary>
    public required string ClassType { get; init; }

    /// <summary>
    ///     ILvl of the character.
    /// </summary>
    public required string ILvl { get; set; }

    /// <summary>
    ///     Raid tracker items.
    /// </summary>
    public required ICollection<TrackerItem> Tracker { get; set; } = [];

    /// <summary>
    ///     Character preferences.
    /// </summary>
    public required CharacterPreferences Preferences { get; init; }

    /// <summary>
    ///     Create a new <see cref="Character"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="name"></param>
    /// <param name="classType"></param>
    /// <param name="iLvl"></param>
    /// <returns></returns>
    public static Character Create(Guid userId, string name, string classType, string iLvl)
    {
        var character = new Character
        {
            CharacterId = Guid.NewGuid(),
            Name = StringUtil.CapitalizeFirstLetter(name),
            OwnerId = userId,
            ClassType = classType,
            ILvl = iLvl,
            Tracker = [],
            Preferences = new CharacterPreferences
            {
                ResetTracker = []
            }
        };

        character.DomainEvents.Add(new CharacterCreatedEvent
        {
            UserId = character.OwnerId,
            CharacterId = character.CharacterId,
            CharacterName = character.Name
        });

        return character;
    }

    /// <summary>
    ///     Update the <see cref="Character"/>.
    /// </summary>
    /// <param name="iLvl"></param>
    public void Update(string iLvl)
    {
        ILvl = iLvl;

        DomainEvents.Add(new CharacterUpdatedEvent
        {
            UserId = OwnerId,
            CharacterId = CharacterId,
            ILvl = ILvl
        });
    }

    /// <summary>
    ///     Update the tracker of the <see cref="Character"/>.
    /// </summary>
    /// <param name="item"></param>
    public void UpdateTracker(TrackerItem item)
    {
        var existingItem = Tracker
            .FirstOrDefault(x => x.RaidType == item.RaidType);

        if (existingItem is not null)
            Tracker.Remove(existingItem);

        if (item.Progress is not RaidProgress.No)
            Tracker.Add(item);

        DomainEvents.Add(new CharacterTrackerUpdatedEvent
        {
            UserId = OwnerId,
            CharacterId = CharacterId,
            TrackerItem = item
        });
    }

    /// <summary>
    ///     Update the reset tracker preferences of the <see cref="Character"/>.
    /// </summary>
    /// <param name="item"></param>
    public void UpdatePreferencesResetTracker(TrackerItem item)
        => Preferences.UpdateResetTracker(item);

    /// <summary>
    ///     Reset the tracker of the <see cref="Character"/> with the reset tracker items from preferences.
    /// </summary>
    public void ResetTracker()
    {
        Tracker = Preferences.ResetTracker;

        DomainEvents.Add(new CharacterTrackerResetEvent
        {
            UserId = OwnerId,
            CharacterId = CharacterId,
            Tracker = Tracker
        });
    }
}
