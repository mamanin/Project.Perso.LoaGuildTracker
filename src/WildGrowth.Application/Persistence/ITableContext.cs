using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Persistence;

/// <summary>
///     Interface to define table specific behaviors.
/// </summary>
public interface ITableContext
{
    /// <summary>
    ///     <see cref="ITableSet{T}"/> for the <see cref="GuildCharacterRelation"/> entities.
    /// </summary>
    ITableSet<GuildCharacterRelation> GuildCharacterRelations { get; }

    /// <summary>
    ///     <see cref="ITableSet{T}"/> for the <see cref="UserGuildRelation"/> entities.
    /// </summary>
    ITableSet<UserGuildRelation> UserGuildRelations { get; }

    /// <summary>
    ///     <see cref="ITableSet{T}"/> for the <see cref="UserCharacterRelation"/> entities.
    /// </summary>
    ITableSet<UserCharacterRelation> UserCharacterRelations { get; }

    /// <summary>
    ///     <see cref="ITableSet{T}"/> for the <see cref="GuildEventRelation"/> entities.
    /// </summary>
    ITableSet<GuildEventRelation> GuildEventRelations  { get; }

    /// <summary>
    ///     <see cref="ITableSet{T}"/> for the <see cref="GuildSharedCode"/> entities.
    /// </summary>
    ITableSet<GuildSharedCode> GuildSharedCodes { get; }

    /// <summary>
    ///     <see cref="ITableSet{T}"/> for the <see cref="UserAccessRole"/> entities.
    /// </summary>
    ITableSet<UserAccessRole> UserAccessRoles { get; }

    /// <summary>
    ///     <see cref="ITableSet{T}"/> for the <see cref="EntityAuditTrail"/> entities.
    /// </summary>
    ITableSet<EntityAuditTrail> EntityAuditTrails { get; }

    /// <summary>
    ///     <see cref="ITableSet{T}"/> for the <see cref="EntityDiscordRelation"/> entities.
    /// </summary>
    ITableSet<EntityDiscordRelation> EntityDiscordRelations { get; }
}
