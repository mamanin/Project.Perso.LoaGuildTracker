using WildGrowth.Domain.Domain.Entities.Abstractions;

namespace WildGrowth.Domain.Domain.Entities.Configurations.Abstractions;

/// <summary>
///     Represents a configuration document entity in the cosmos db.
/// </summary>
public abstract record ConfigurationDocumentEntity : DocumentEntity
{
    /// <summary>
    ///     Name of the entity.
    /// </summary>
    public required string Label { get; init; }

    /// <summary>
    ///     Type of the entity.
    /// </summary>
    public required string Type { get; init; }
}
