using Riok.Mapperly.Abstractions;
using WildGrowth.Application.Application.Commands;
using WildGrowth.Application.Application.Models.Requests;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;

namespace WildGrowth.Application.Mappers.AppData;

/// <summary>
///     Mapper for the <see cref="Character"/> entity.
/// </summary>
[Projectable, Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class CharacterMapper
{
    /// <summary>
    ///     Map a <see cref="CreateCharacterCommand"/> to a <see cref="Character"/>.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [MapperIgnoreTarget(nameof(Character.Id))]
    [MapperIgnoreTarget(nameof(Character.DocumentId))]
    [MapValue(nameof(Character.CharacterId), Use = nameof(GenerateGuid))]
    [MapValue(nameof(Character.Tracker), Use = nameof(GenerateTracker))]
    public static partial Character MapToCharacter(CreateCharacterRequest request);

    #region Methods

    /// <summary>
    ///     Generate a new <see cref="Guid"/>.
    /// </summary>
    /// <returns></returns>
    private static Guid GenerateGuid()
        => Guid.NewGuid();

    /// <summary>
    ///     Generate a new <see cref="ICollection{T}"/> of <see cref="TrackerItem"/>.
    /// </summary>
    /// <returns></returns>
    private static ICollection<TrackerItem> GenerateTracker()
        => [];

    #endregion
}
