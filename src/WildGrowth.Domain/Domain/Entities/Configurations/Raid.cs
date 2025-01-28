using WildGrowth.Domain.Domain.Entities.Abstractions;
using WildGrowth.Domain.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Domain.Entities.Configurations.Abstractions;
using WildGrowth.Domain.Domain.Entities.Configurations.Objects;

namespace WildGrowth.Domain.Domain.Entities.Configurations;

/// <summary>
///     Represents a raid entity in the cosmos db.
/// </summary>
public record Raid : ConfigurationDocumentEntity
{
    /// <inheritdoc />
    public override DocumentType DocumentType { get; protected init; } = DocumentType.RaidDocument;

    /// <summary>
    ///     Image url of the raid.
    /// </summary>
    public required string ImageUrl { get; init; }

    /// <summary>
    ///     Order of the raid.
    /// </summary>
    public required int Order { get; init; }

    /// <summary>
    ///     Gates data of the raid.
    /// </summary>
    public required ICollection<StringValueEntity<ICollection<Gate>>> GatesPersistence { get; init; } = default!;

    /// <summary>
    ///     EF Private constructor.
    /// </summary>
    private Raid() { }
}
