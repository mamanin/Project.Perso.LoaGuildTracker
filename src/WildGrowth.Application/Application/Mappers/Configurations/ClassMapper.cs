using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mapper.Attributes;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Application.Mappers.Configurations;

/// <summary>
///     Mapper for the <see cref="Class"/> entity.
/// </summary>
[Projectable, Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class ClassMapper
{
    /// <summary>
    ///     Map a <see cref="Class"/> entity to a <see cref="ClassResponse"/>.
    /// </summary>
    /// <param name="class"></param>
    /// <returns></returns>
    public static partial ClassResponse MapToClassResponse(Class @class);
}
