namespace WildGrowth.Domain.Entities.Configurations;

/// <summary>
///     Represents a gate entity in the cosmos db.
/// </summary>
public class GateEntity
{
    /// <summary>
    ///     Number of the gate.
    /// </summary>
    public int Number { get; set; }
    
    /// <summary>
    ///     Type of the gate.
    /// </summary>
    public int Gold { get; set; }
    
    /// <summary>
    ///     Minimum item level of the gate.
    /// </summary>
    public required string iLvlMin { get; set; }
}