using System.Text.Json.Serialization;
using WildGrowth.Domain.Entities.Types;

namespace WildGrowth.Domain.Entities.Abstractions;

/// <summary>
///     Represents a document entity in the cosmos db.
/// </summary>
public abstract class DocumentEntity : DomainEntity
{
    /// <summary>
    ///     Identifier of the document.
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    ///     Type of the document.
    /// </summary>
    public abstract DocumentType DocumentType { get; set; }
    
    /// <summary>
    ///     Timestamp of the document.
    /// </summary>
    [JsonPropertyName("_ts")]
    public long Timestamp { get; set; }
}