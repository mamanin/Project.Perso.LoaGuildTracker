using System.Text.Json.Serialization;
using WildGrowth.Domain.Entities.Tables.Abstractions;

namespace WildGrowth.Domain.Entities.Tables;

/// <summary>
///     Represents the user access roles.
/// </summary>
public record UserAccessRole : NotifyingTableEntity
{
    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public required Guid UserId
    {
        get => Guid.Parse(PartitionKey);
        init => PartitionKey = value.ToString();
    }

    /// <summary>
    ///     Path to the resource.
    /// </summary>
    public required string Path
    {
        get => RowKey.Replace("%2F", "/");
        init => RowKey = value.Replace("/", "%2F");
    }

    /// <summary>
    ///     Roles of the user.
    /// </summary>
    [JsonIgnore]
    public required string[] Roles
    {
        get => RolesPersistence.Split(',');
        init => RolesPersistence = string.Join(',', value);
    }
    
    /// <summary>
    ///     Roles of the user.
    /// </summary>
    private string RolesPersistence { get; init; } = string.Empty;

    /// <summary>
    ///     Create a new <see cref="UserAccessRole"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="path"></param>
    /// <param name="roles"></param>
    /// <returns></returns>
    public static UserAccessRole Create(Guid userId, string path, string[] roles)
        => new()
        {
            UserId = userId,
            Path = path,
            Roles = roles
        };
}
