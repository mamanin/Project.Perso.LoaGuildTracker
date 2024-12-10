using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.Configurations.Abstractions;
using WildGrowth.Domain.Entities.Configurations.Objects;
using WildGrowth.Domain.Entities.Configurations.Types;
using static WildGrowth.Domain.Erreurs.ErrorsConstants;

namespace WildGrowth.Domain.Entities.Configurations;

/// <summary>
///     Represents a raid entity in the cosmos db.
/// </summary>
public record Raid : ConfigurationDocumentEntity
{
    /// <summary>
    ///     Identifier of the raid.
    /// </summary>
    public override DocumentType DocumentType { get; set; } = DocumentType.RaidDocument;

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
    public required ICollection<KeyValueEntity<GateType, ICollection<Gate>>> GatesPersistence { get; init; } = default!;
}