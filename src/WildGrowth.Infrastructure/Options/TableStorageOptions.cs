using System.ComponentModel.DataAnnotations;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Options.Abstractions;

namespace WildGrowth.Options;

/// <summary>
///     Options for the table storage.
/// </summary>
public class TableStorageOptions : ISettingOptions
{
    /// <inheritdoc />
    public static string OptionsKey => "TableStorage";

    /// <summary>
    ///     Endpoint to the table storage service.
    /// </summary>
    [Required]
    public required string Endpoint { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="UserAccessRole"/>s are stored.
    /// </summary>
    [Required]
    public required string UserAccessRolesTableName { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="GuildCharacterRelation"/>s are stored.
    /// </summary>
    [Required]
    public required string GuildCharacterTableName { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="UserCharacterRelation"/>s are stored.
    /// </summary>
    [Required]
    public required string UserCharacterTableName { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="UserGuildRelation"/>s are stored.
    /// </summary>
    [Required]
    public required string UserGuildTableName { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="GuildEventRelation"/>s are stored.
    /// </summary>
    [Required]
    public required string GuildEventTableName { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="GuildSharedCode"/>s are stored.
    /// </summary>
    [Required]
    public required string GuildSharedCodesTableName { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="EntityAuditTrail"/>s are stored.
    /// </summary>
    [Required]
    public required string EntityAuditTrailsTableName { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="EntityDiscordRelation"/>s are stored.
    /// </summary>
    [Required]
    public required string EntityDiscordTableName { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="JobExecutionLock"/>s are stored.
    /// </summary>
    [Required]
    public required string JobExecutionLocksTableName { get; init; }
}
