using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Responses;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Application.Mappers.Configurations;

[Projectable, Mapper]
public partial class ClassMapper
{
    [MapperIgnoreSource(nameof(Raid.DocumentId))]
    [MapperIgnoreSource(nameof(Raid.DocumentType))]
    [MapperIgnoreSource(nameof(Raid.DomainEvents))]
    public static partial ClassResponse MapFromClass(Class @class);
}
