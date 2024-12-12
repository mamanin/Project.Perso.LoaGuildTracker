using WildGrowth.Domain.Entities.Configurations.Objects;

namespace WildGrowth.Application.Responses;

public class ClassResponse
{
    public required string Id { get; set; }
    public required string Label { get; set; }
    public required string Type { get; set; }
    public required string Group { get; init; }
    public required string Role { get; init; }
    public required string ImageUrl { get; init; }
    public required string IconUrl { get; init; }
    public required ICollection<Link> Links { get; init; } = default!;
}
