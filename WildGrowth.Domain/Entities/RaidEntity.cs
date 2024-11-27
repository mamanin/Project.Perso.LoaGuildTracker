using System.Collections.Frozen;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Types;

namespace WildGrowth.Domain.Entities;

/// <summary>
///     Represents a raid entity in the cosmos db.
/// </summary>
public class RaidEntity : DocumentEntity
{
    /// <summary>
    ///     Identifier of the raid.
    /// </summary>
    public override DocumentType DocumentType { get; set; } = DocumentType.RaidDocument;

    /// <summary>
    ///     Name of the raid.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    ///     Type of the raid.
    /// </summary>
    public required string Type { get; set; }
    
    /// <summary>
    ///     Image url of the raid.
    /// </summary>
    public required string ImageUrl { get; set; }
    
    /// <summary>
    ///     Order of the raid.
    /// </summary>
    public int Order { get; set; }

    /// <summary>
    ///     Gates of the raid.
    /// </summary>
    public required FrozenDictionary<GateType, List<GateEntity>> Gates { get; set; }
}