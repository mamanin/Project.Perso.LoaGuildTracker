using System.Text.Json.Serialization;
using Azure;
using Azure.Data.Tables;
using WildGrowth.Domain.Entities.Abstractions;

namespace WildGrowth.Domain.Entities.Tables;

/// <summary>
///     Represents the user access roles.
/// </summary>
public record UserAccessRole : DomainEntity, ITableEntity
{
    /// <inheritdoc />
    public string PartitionKey { get; set; } = string.Empty;

    /// <inheritdoc />
    public string RowKey { get; set; } = string.Empty;

    /// <inheritdoc />
    public DateTimeOffset? Timestamp { get; set; }

    /// <inheritdoc />
    public ETag ETag { get; set; }
    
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
        set => RolesPersistence = string.Join(',', value);
    }
    
    /// <summary>
    ///     Roles of the user.
    /// </summary>
    public string RolesPersistence { get; set; } = string.Empty;
}
