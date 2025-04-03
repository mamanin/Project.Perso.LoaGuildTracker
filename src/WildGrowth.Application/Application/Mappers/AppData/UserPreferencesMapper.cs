using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Mappers.AppData;

/// <summary>
///     Mapper for the <see cref="UserPreferences"/> entity.
/// </summary>
[Projectable, Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class UserPreferencesMap 
{
    /// <summary>
    ///     Map a <see cref="UserPreferences"/> to a <see cref="UserPreferencesResponse"/>.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [MapProperty(nameof(UserPreferences.UserId), nameof(UserPreferencesResponse.Id))]
    public static partial UserPreferencesResponse MapToUserPreferencesResponse(UserPreferences request);
}
