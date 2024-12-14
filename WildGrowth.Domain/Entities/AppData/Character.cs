using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Domain.Entities.AppData;

/// <summary>
///     Represents the character entity.
/// </summary>
public record Character : DocumentEntity
{
    /// <inheritdoc />
    public override DocumentType DocumentType => DocumentType.CharacterDocument;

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
    public required string ILvl { get; init; }

    /// <summary>
    ///     Raid tracker items.
    /// </summary>
    public required ICollection<TrackerItem> Tracker { get; init; } = [];
}
