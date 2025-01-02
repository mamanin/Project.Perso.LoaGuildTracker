using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="Guild"/> entity.
/// </summary>
public class GuildResponse
{
    public required string Id { get; init; }
    public Guid GuildId { get; init; }
    public required string Name { get; init; }
    public Guid Owner { get; init; }
}
