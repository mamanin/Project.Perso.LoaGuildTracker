using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Domain.Domain.Entities.AppData;

namespace WildGrowth.Application.Application.Mappers.AppData;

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
