using WildGrowth.Domain.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Domain.Entities.Configurations;
using WildGrowth.Domain.Domain.Entities.Configurations.Objects;

namespace WildGrowth.Application.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="Class"/> entity.
/// </summary>
public class ClassResponse
{
    public required string Label { get; init; }
    public required string Type { get; init; }
    public required ClassGroupType Group { get; init; }
    public required ClassRolesType Role { get; init; }
    public required string ImageUrl { get; init; }
    public required string IconUrl { get; init; }
    public required List<Link> Links { get; init; } = default!;
}
