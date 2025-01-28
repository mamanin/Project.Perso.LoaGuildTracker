using WildGrowth.Domain.Domain.Entities.Abstractions;
using WildGrowth.Domain.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Domain.Entities.AppData.Objects;
using WildGrowth.Domain.Domain.Events;
using WildGrowth.Domain.Domain.Utils;

namespace WildGrowth.Domain.Domain.Entities.AppData;

/// <summary>
///     Represents the character entity.
/// </summary>
public record Character : DocumentEntity
{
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
    public required ICollection<TrackerItem> Tracker { get; init; } = [];

    /// <summary>
    ///     EF Private constructor.
    /// </summary>
    private Character() { }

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
            Tracker = []
        };

        character.DomainEvents.Add(new CharacterCreatedEvent
        {
            UserId = userId,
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
}
