using WildGrowth.Domain.Domain.Entities.AppData;

namespace WildGrowth.Application.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="User"/> entity.
/// </summary>
public class UserResponse
{
    public required Guid Id { get; init; }
    public required string Pseudo { get; init; }
}
