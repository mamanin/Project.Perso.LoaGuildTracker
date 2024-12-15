using Azure;
using Azure.Data.Tables;

namespace WildGrowth.Domain.Entities.Relations;

/// <summary>
///     Represents a registration of a user to a guild.
/// </summary>
public record UserGuildRelation : ITableEntity
{
    /// <inheritdoc />
    public required string PartitionKey { get; set; }

    /// <inheritdoc />
    public required string RowKey { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? Timestamp { get; set; }

    /// <inheritdoc />
    public ETag ETag { get; set; }

    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public Guid UserId
    {
        get => Guid.Parse(PartitionKey);
        init => PartitionKey = value.ToString();
    }

    /// <summary>
    ///     Identifier of the guild.
    /// </summary>
    public Guid GuildId
    {
        get => Guid.Parse(RowKey);
        init => RowKey = value.ToString();
    }

    /// <summary>
    ///     Name of the guild.
    /// </summary>
    public required string GuildName { get; init; }
}
