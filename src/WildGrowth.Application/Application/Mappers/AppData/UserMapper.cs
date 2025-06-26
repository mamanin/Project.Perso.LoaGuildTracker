using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mapper.Attributes;
using WildGrowth.Domain.Entities.AppData;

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
    /// <param name="request"></param>
    /// <returns></returns>
    [MapProperty(nameof(User.UserId), nameof(UserResponse.Id))]
    public static partial UserResponse MapToUserResponse(User request);
}
