namespace WildGrowth.Domain.Domain.Entities.Configurations.Objects;

/// <summary>
///     Represents a gate entity in the cosmos db.
/// </summary>
public record Gate
{
    /// <summary>
    ///     Number of the gate.
    /// </summary>
    public int Number { get; init; }

    /// <summary>
    ///     Type of the gate.
    /// </summary>
    public int Gold { get; init; }

    /// <summary>
    ///     Minimum item level of the gate.
    /// </summary>
    public required string ILvlMin { get; init; }
}
