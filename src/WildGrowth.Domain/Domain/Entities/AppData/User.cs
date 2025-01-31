using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Events;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Entities.AppData;

/// <summary>
///     Represents the user entity.
/// </summary>
public record User : DocumentEntity
{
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
    ///     EF Private constructor.
    /// </summary>
    private User() { }

    /// <summary>
    ///     Create a new <see cref="User"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public static User Create(Guid userId)
    {
        var user = new User
        {
            UserId = userId,
            Pseudo = string.Empty
        };

        user.DomainEvents.Add(new UserCreatedEvent
        {
            UserId = userId
        });

        return user;
    }
}
