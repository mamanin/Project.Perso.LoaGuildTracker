using System.Collections.Frozen;
using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Responses;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Domain.Entities.Configurations.Objects;
using WildGrowth.Domain.Entities.Configurations.Types;

namespace WildGrowth.Application.Mappers.Configurations;

[Projectable, Mapper]
public partial class RaidMapper
{
    [MapperIgnoreSource(nameof(Raid.Timestamp))]
    [MapperIgnoreSource(nameof(Raid.DocumentId))]
    [MapperIgnoreSource(nameof(Raid.DocumentType))]
    [MapperIgnoreSource(nameof(Raid.DomainEvents))]
    [MapProperty(nameof(Raid.GatesPersistence), nameof(RaidResponse.Gates), Use = nameof(MapGates))]
    public static partial RaidResponse MapFromRaid(Raid raid);

    private static IReadOnlyDictionary<GateDifficulty, List<Gate>> MapGates(ICollection<KeyValueEntity<GateDifficulty, ICollection<Gate>>> gates)
        => gates
            .ToDictionary(
                i => i.Key,
                i => i.Value.ToList());
}