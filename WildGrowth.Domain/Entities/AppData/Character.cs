using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Domain.Entities.AppData;

public record Character : DocumentEntity
{
    public override DocumentType DocumentType { get; init; } = DocumentType.CharacterDocument;
    
    public Guid CharacterId
    {
        get => DocumentId;
        init => DocumentId = value;
    }
    
    // TODO: Add other props
}
