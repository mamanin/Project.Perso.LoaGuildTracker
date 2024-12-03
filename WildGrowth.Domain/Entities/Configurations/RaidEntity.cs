using System.Collections.Frozen;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.Configurations.Abstractions;
using WildGrowth.Domain.Entities.Configurations.Types;

namespace WildGrowth.Domain.Entities.Configurations;

/// <summary>
///     Represents a raid entity in the cosmos db.
/// </summary>
public class RaidEntity : ConfigurationDocumentEntity
{
    /// <summary>
    ///     Identifier of the raid.
    /// </summary>
    public override DocumentType DocumentType { get; set; } = DocumentType.RaidDocument;
    
    /// <summary>
    ///     Image url of the raid.
    /// </summary>
    public required string ImageUrl { get; set; }
    
    /// <summary>
    ///     Order of the raid.
    /// </summary>
    public required int Order { get; set; }

    /// <summary>
    ///     Gates of the raid.
    /// </summary>
    public required FrozenDictionary<GateType, List<GateEntity>> Gates { get; init; }
}