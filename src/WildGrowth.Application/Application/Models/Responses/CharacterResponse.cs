using WildGrowth.Domain.Domain.Entities.AppData;

namespace WildGrowth.Application.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="Character"/> entity.
/// </summary>
public class CharacterResponse
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string ClassType { get; init; }
    public required string ILvl { get; init; }
}
