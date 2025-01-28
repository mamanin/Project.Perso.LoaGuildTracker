using WildGrowth.Domain.Domain.Entities.Abstractions;
using WildGrowth.Domain.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Domain.Domain.Entities.AppData;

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
        => new()
        {
            UserId = userId,
            Pseudo = string.Empty
        };
}
