using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="User"/> entity.
/// </summary>
public class UserResponse
{
    public required string Id { get; init; }
    public Guid UserId { get; init; }
    public required string Pseudo { get; init; }
}
