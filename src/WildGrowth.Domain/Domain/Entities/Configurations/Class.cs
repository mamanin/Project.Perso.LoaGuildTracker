using WildGrowth.Domain.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Domain.Entities.Configurations.Abstractions;
using WildGrowth.Domain.Domain.Entities.Configurations.Objects;

namespace WildGrowth.Domain.Domain.Entities.Configurations;

/// <summary>
///     Represents a class entity in the cosmos db.
/// </summary>
public record Class : ConfigurationDocumentEntity
{
    /// <inheritdoc />
    public override DocumentType DocumentType { get; protected init; } = DocumentType.ClassDocument;

    /// <summary>
    ///    Group of the class.
    /// </summary>
    public required ClassGroupType Group { get; init; }

    /// <summary>
    ///    Role of the class.
    /// </summary>
    public required ClassRolesType Role { get; init; }

    /// <summary>
    ///    ImageUrl of the class.
    /// </summary>
    public required string ImageUrl { get; init; }

    /// <summary>
    ///    IconUrl of the class.
    /// </summary>
    public required string IconUrl { get; init; }

    /// <summary>
    ///     Gates of the raid.
    /// </summary>
    public required ICollection<Link> Links { get; init; } = default!;

    /// <summary>
    ///     EF Private constructor.
    /// </summary>
    private Class() { }
}
