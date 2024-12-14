using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.Configurations.Objects;

namespace WildGrowth.Application.Responses;

public class ClassResponse
{
    public required string Id { get; init; }
    public required string Label { get; init; }
    public required string Type { get; init; }
    public required ClassGroupType Group { get; init; }
    public required ClassRolesType Role { get; init; }
    public required string ImageUrl { get; init; }
    public required string IconUrl { get; init; }
    public required ICollection<Link> Links { get; init; } = default!;
}
