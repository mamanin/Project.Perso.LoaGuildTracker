using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Domain.Entities.AppData;

public record Guild : DocumentEntity
{
    public override DocumentType DocumentType { get; init; } = DocumentType.GuildDocument;
    
    public Guid GuildId
    {
        get => DocumentId;
        init => DocumentId = value;
    }

    public required string Name { get; init; }
    
    public Guid GuildMaster { get; init; }
    
    public Guid SharedCode { get; init; }
    
    // TODO: Add other props
}
