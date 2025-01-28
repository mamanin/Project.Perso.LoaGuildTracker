using System.ComponentModel.DataAnnotations;
using WildGrowth.Domain.Domain.Entities.Tables;

namespace WildGrowth.Infrastructure.Options;

/// <summary>
///     Options for the table storage.
/// </summary>
public class TableStorageOptions
{
    /// <summary>
    ///		The options key.
    /// </summary>
    public const string OptionsKey = "TableStorage";

    /// <summary>
    ///		Connection string to the table storage.
    /// </summary>
    [Required]
    public required string ConnectionString { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="UserAccessRole"/> are stored.
    /// </summary>
    [Required]
    public required string UserAccessRolesTableName { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="GuildCharacterRelation"/> are stored.
    /// </summary>
    [Required]
    public required string GuildCharacterTableName { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="UserCharacterRelation"/> are stored.
    /// </summary>
    [Required]
    public required string UserCharacterTableName { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="UserGuildRelation"/> are stored.
    /// </summary>
    [Required]
    public required string UserGuildTableName { get; init; }

    /// <summary>
    ///     Name of the table where <see cref="GuildSharedCode"/> are stored.
    /// </summary>
    [Required]
    public required string GuildSharedCodeTableName { get; init; }
}
