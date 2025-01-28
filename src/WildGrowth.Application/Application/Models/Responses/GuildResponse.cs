using WildGrowth.Domain.Domain.Entities.AppData;

namespace WildGrowth.Application.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="Guild"/> entity.
/// </summary>
public class GuildResponse
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public Guid? Owner { get; init; }
}
