using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Domain.Entities.AppData;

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
    ///     List of raids preferences.
    /// </summary>
    public required ICollection<RaidPreferences> RaidsPreferences { get; init; } = default!;

    /// <summary>
    ///     List of characters preferences.
    /// </summary>
    public required ICollection<CharacterPreferences> CharactersPreferences { get; init; } = default!;

    // EF Private constructor.
    private UserPreferences() { }
    
    /// <summary>
    ///     Create a new <see cref="UserPreferences"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public static UserPreferences Create(Guid userId)
    {
        var userPreferences = new UserPreferences
        {
            UserId = userId,
            RaidsPreferences = [],
            CharactersPreferences = []
        };

        return userPreferences;
    }
}
