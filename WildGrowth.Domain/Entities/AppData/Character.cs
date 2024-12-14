using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Domain.Entities.AppData;

public record Character : DocumentEntity
{
    public override DocumentType DocumentType => DocumentType.CharacterDocument;

    public Guid CharacterId
    {
        get => DocumentId;
        init => DocumentId = value;
    }

    public required string Name { get; init; }

    public required string ClassType { get; init; }

    public required string ILvl { get; init; }

    public required ICollection<TrackerItem> Tracker { get; init; } = [];
}
