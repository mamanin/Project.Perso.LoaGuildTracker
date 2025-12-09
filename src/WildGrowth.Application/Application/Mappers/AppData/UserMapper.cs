using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mapper.Attributes;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Mappers.AppData;

/// <summary>
///     Mapper for the <see cref="User"/> entity.
/// </summary>
[Projectable, Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class UserMapper
{
    /// <summary>
    ///     Map a <see cref="User"/> to a <see cref="UserResponse"/>.
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    [MapProperty(nameof(User.UserId), nameof(UserResponse.Id))]
    public static partial UserResponse MapToUserResponse(User user);
}
