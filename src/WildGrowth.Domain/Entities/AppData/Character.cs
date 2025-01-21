using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData.Objects;
using WildGrowth.Domain.Events;
using WildGrowth.Domain.Utils;

namespace WildGrowth.Domain.Entities.AppData;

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

    public void Update(string iLvl)
    {
        ILvl = iLvl;

        // TODO: send event
    }

    public void UpdateTracker(TrackerItem item)
    {
        var existingItem = Tracker
            .FirstOrDefault(x => x.RaidType == item.RaidType);
        
        if (existingItem is not null)
            Tracker.Remove(existingItem);
        
        Tracker.Add(item);
        
        // TODO: send event
    }
}
