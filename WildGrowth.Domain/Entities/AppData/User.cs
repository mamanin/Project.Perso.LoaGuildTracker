using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Domain.Entities.AppData;

/// <summary>
///     Represents the user entity.
/// </summary>
public record User : DocumentEntity
{
    /// <inheritdoc />
    public override DocumentType DocumentType => DocumentType.UserDocument;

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
}
