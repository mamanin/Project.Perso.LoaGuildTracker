using WildGrowth.Domain.Entities.Configurations.Objects;
using WildGrowth.Domain.Entities.Configurations.Types;

namespace WildGrowth.Application.Responses;

public class ClassResponse
{
    public required string Id { get; set; }
    public required string Label { get; set; }
    public required string Type { get; set; }
    public required ClassGroupType Group { get; init; }
    public required ClassRolesType Role { get; init; }
    public required string ImageUrl { get; init; }
    public required string IconUrl { get; init; }
    public required ICollection<Link> Links { get; init; } = default!;
}
