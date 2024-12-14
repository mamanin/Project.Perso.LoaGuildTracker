using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Domain.Entities.AppData;

public record User : DocumentEntity
{
    public override DocumentType DocumentType { get; init; } = DocumentType.UserDocument;
    
    public Guid UserId
    {
        get => DocumentId;
        init => DocumentId = value;
    }
    
    // TODO: Add other props
}
