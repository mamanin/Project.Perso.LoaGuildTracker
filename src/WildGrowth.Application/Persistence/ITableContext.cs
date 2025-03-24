using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Repositories.Tables.Clients;

namespace WildGrowth.Persistence;

/// <summary>
///     Interface to define table specific behaviors.
/// </summary>
public interface ITableContext
{
    /// <summary>
    ///     <see cref="ITableSet{T}"/> for the <see cref="GuildCharacterRelation"/> entity.
    /// </summary>
    ITableSet<GuildCharacterRelation> GuildCharacterRelations { get; }
    
    /// <summary>
    ///     <see cref="ITableSet{T}"/> for the <see cref="UserGuildRelation"/> entity.
    /// </summary>
    ITableSet<UserGuildRelation> UserGuildRelations { get; }
    
    /// <summary>
    ///     <see cref="ITableSet{T}"/> for the <see cref="UserCharacterRelation"/> entity.
    /// </summary>
    ITableSet<UserCharacterRelation> UserCharacterRelations { get; }
    
    /// <summary>
    ///     <see cref="ITableSet{T}"/> for the <see cref="GuildSharedCode"/> entity.
    /// </summary>
    ITableSet<GuildSharedCode> GuildSharedCodes { get; }
    
    /// <summary>
    ///     <see cref="ITableSet{T}"/> for the <see cref="UserAccessRole"/> entity.
    /// </summary>
    ITableSet<UserAccessRole> UserAccessRoles { get; }
}
