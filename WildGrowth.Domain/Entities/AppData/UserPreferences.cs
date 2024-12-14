using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Domain.Entities.AppData;

public record UserPreferences : DocumentEntity
{
    public override DocumentType DocumentType { get; init; } = DocumentType.UserPreferencesDocument;
    
    public Guid UserId
    {
        get => DocumentId;
        init => DocumentId = value;
    }

    public required ICollection<CharacterPreferences> CharactersPreferences { get; init; }
}
