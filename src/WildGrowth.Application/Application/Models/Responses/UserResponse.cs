using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="User"/> entity.
/// </summary>
public class UserResponse
{
    public required Guid Id { get; init; }
    public required string Pseudo { get; init; }
    public required UserPreferences Preferences { get; init; }
}
