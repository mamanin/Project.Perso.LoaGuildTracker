using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Domain.Entities.Configurations.Objects;

namespace WildGrowth.Application.Mappers.Configurations;

/// <summary>
///     Mapper for the <see cref="Raid"/> entity.
/// </summary>
[Projectable, Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class RaidMapper
{
    /// <summary>
    ///     Map a <see cref="Raid"/> entity to a <see cref="RaidResponse"/>.
    /// </summary>
    /// <param name="raid"></param>
    /// <returns></returns>
    [MapProperty(nameof(Raid.GatesPersistence), nameof(RaidResponse.Gates), Use = nameof(MapGates))]
    public static partial RaidResponse MapFromRaid(Raid raid);

    #region Methods

    /// <summary>
    ///     Map a <see cref="Raid"/> entity to a <see cref="RaidResponse"/>.
    /// </summary>
    /// <param name="gates"></param>
    /// <returns></returns>
    protected static IReadOnlyDictionary<GateDifficultyType, List<Gate>> MapGates(ICollection<KeyValueEntity<GateDifficultyType, ICollection<Gate>>> gates)
        => gates
            .ToDictionary(
                i => i.Key,
                i => i.Value.ToList());

    #endregion
}
