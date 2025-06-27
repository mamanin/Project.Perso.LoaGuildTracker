using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mapper.Attributes;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Application.Mappers.AppData;

/// <summary>
///     Mapper for the <see cref="User"/> entity.
/// </summary>
[Projectable, Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class UserMapper
{
    /// <summary>
    ///     Map a <see cref="User"/> to a <see cref="UserResponse"/>.
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    [MapProperty(nameof(User.UserId), nameof(UserResponse.Id))]
    public static partial UserResponse MapToUserResponse(User user);
    
    /// <summary>
    ///     Map a <see cref="UpdateUserRaidPreferencesRequest"/> to a <see cref="RaidPreference"/>.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public static partial RaidPreference MapToUserPreferences(UpdateUserRaidPreferencesRequest request);
}
