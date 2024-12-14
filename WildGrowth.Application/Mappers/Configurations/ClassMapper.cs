using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Mappers.AppData;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Application.Mappers.Configurations;

/// <summary>
///     Mapper for the <see cref="Class"/> entity.
/// </summary>
[Projectable, Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class ClassMapper
{
    /// <summary>
    ///     Map a <see cref="Class"/> entity to a <see cref="ClassResponse"/>.
    /// </summary>
    /// <param name="class"></param>
    /// <returns></returns>
    public static partial ClassResponse MapFromClass(Class @class);
}
