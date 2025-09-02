using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for the <see cref="Guild"/> entity.
/// </summary>
public class GuildResponse
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public string? UserColor { get; set; }

    /// <summary>
    ///     Aggregate user-specific settings from a <see cref="UserGuildRelation"/>.
    /// </summary>
    /// <param name="userGuildRelation"></param>
    public void AggregateWithUserSettings(UserGuildRelation userGuildRelation)
    {
        UserColor = userGuildRelation.Color;
    }
}
