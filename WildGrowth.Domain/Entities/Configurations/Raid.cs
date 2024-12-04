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
public class Raid : ConfigurationDocumentEntity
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
    ///     Gates of the raid.
    /// </summary>
    public required Dictionary<GateType, ICollection<Gate>> Gates
    {
        get => _gates ?? throw new ArgumentNullException(string.Format(PropertyNotInitialized, nameof(Gates)));
        init
        {
            _gates = value;
            _gatesPersistence = Gates
                .Select(i => new KeyValueEntity<GateType, Gate> 
                { 
                    Key = i.Key, 
                    Values = i.Value
                }).ToList();
        }
    }

    /// <summary>
    ///     Gates data of the raid.
    /// </summary>
    public ICollection<KeyValueEntity<GateType, Gate>> GatesPersistence
    {
        get => _gatesPersistence ?? throw new ArgumentNullException(string.Format(PropertyNotInitialized, nameof(GatesPersistence)));
        init
        {
            _gatesPersistence = value;
            _gates = GatesPersistence
                .ToDictionary(i => i.Key, i => i.Values);
        }
    }
    
    /// <summary>
    ///     Shadow property for the gates.
    /// </summary>
    private Dictionary<GateType, ICollection<Gate>>? _gates { get; init; }

    /// <summary>
    ///     Shadow property for the gate persistence.
    /// </summary>
    private ICollection<KeyValueEntity<GateType, Gate>>? _gatesPersistence { get; init; }
}