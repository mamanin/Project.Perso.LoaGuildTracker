namespace WildGrowth.Domain.Domain.Entities.Configurations.Objects;

/// <summary>
///     Represents a link entity in the cosmos db.
/// </summary>
public record Link
{
    /// <summary>
    ///     Site of the link.
    /// </summary>
    public required string Site { get; init; }

    /// <summary>
    ///     Url of the link.
    /// </summary>
    public required string Url { get; init; }
}
