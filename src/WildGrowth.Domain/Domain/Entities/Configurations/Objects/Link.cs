namespace WildGrowth.Domain.Entities.Configurations.Objects;

/// <summary>
///     Link entity in the cosmos db.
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
