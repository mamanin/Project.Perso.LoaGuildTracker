using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData.Objects;
using WildGrowth.Domain.Events;
using WildGrowth.Domain.Utils;

namespace WildGrowth.Domain.Entities.AppData;

/// <summary>
///     The user entity.
/// </summary>
public record User : DocumentEntity
{
    // EF Private constructor.
    private User() { }

    /// <inheritdoc />
    public override DocumentType DocumentType { get; protected init; } = DocumentType.UserDocument;

    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public Guid UserId
    {
        get => DocumentId;
        init => DocumentId = value;
    }

    /// <summary>
    ///     Pseudo of the user.
    /// </summary>
    public required string Pseudo { get; init; }

    /// <summary>
    ///     User preferences.
    /// </summary>
    public required UserPreferences Preferences { get; init; }

    /// <summary>
    ///     Create a new <see cref="User"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="pseudo"></param>
    /// <returns></returns>
    public static User Create(Guid userId, string pseudo)
    {
        var user = new User
        {
            UserId = userId,
            Pseudo = pseudo.CapitalizeFirstLetter(),
            Preferences = new UserPreferences
            {
                RaidPreferences = []
            }
        };

        user.DomainEvents.Add(new UserCreatedEvent
        {
            UserId = user.UserId
        });

        return user;
    }

    /// <summary>
    ///     Update the raid preferences of the <see cref="User"/>.
    /// </summary>
    /// <param name="preference"></param>
    public void UpdatePreferences(RaidPreference preference)
        => Preferences.UpdateRaidPreference(preference);
}
