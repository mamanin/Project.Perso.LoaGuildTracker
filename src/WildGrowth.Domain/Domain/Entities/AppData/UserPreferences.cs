using WildGrowth.Domain.Domain.Entities.Abstractions;
using WildGrowth.Domain.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Domain.Entities.AppData.Objects;

namespace WildGrowth.Domain.Domain.Entities.AppData;

/// <summary>
///     Represents the user preferences entity.
/// </summary>
public record UserPreferences : DocumentEntity
{
    /// <inheritdoc />
    public override DocumentType DocumentType { get; protected init; } = DocumentType.UserPreferencesDocument;

    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public Guid UserId
    {
        get => DocumentId;
        init => DocumentId = value;
    }

    /// <summary>
    ///     List of characters preferences.
    /// </summary>
    public required ICollection<CharacterPreferences> CharactersPreferences { get; init; } = default!;

    /// <summary>
    ///     EF Private constructor.
    /// </summary>
    private UserPreferences() { }
}
