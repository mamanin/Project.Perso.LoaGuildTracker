using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.Configurations.Abstractions;
using WildGrowth.Domain.Entities.Configurations.Objects;

namespace WildGrowth.Domain.Entities.Configurations;

/// <summary>
///     Represents a class entity in the cosmos db.
/// </summary>
public record Class : ConfigurationDocumentEntity
{
    /// <summary>
    ///     Identifier of the class.
    /// </summary>
    public override DocumentType DocumentType { get; set; } = DocumentType.ClassDocument;

    /// <summary>
    ///    Group of the class.
    /// </summary>
    public required string Group { get; init; }

    /// <summary>
    ///    Role of the class.
    /// </summary>
    public required string Role { get; init; }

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
}
