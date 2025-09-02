using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Domain.Entities.Configurations.Objects;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="Raid"/> entity.
/// </summary>
public class RaidResponse
{
    public required string Label { get; init; }
    public required string Type { get; init; }
    public required string ImageUrl { get; init; }
    public required int Order { get; init; }
    public required IReadOnlyDictionary<string, IEnumerable<GateResponse>> Gates { get; set; }

    /// <summary>
    ///     Response for the <see cref="Gate"/> entity.
    /// </summary>
    public class GateResponse
    {
        public int Number { get; init; }
        public int Gold { get; init; }
        public required string ILvlMin { get; init; }
    }
}
