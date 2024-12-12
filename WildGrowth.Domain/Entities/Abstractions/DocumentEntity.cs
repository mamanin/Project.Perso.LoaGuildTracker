using System.Text.Json.Serialization;
using WildGrowth.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Domain.Entities.Abstractions;

/// <summary>
///     Represents a document entity in the cosmos db.
/// </summary>
public abstract record DocumentEntity : DomainEntity
{
    /// <summary>
    ///     Primary key of the document.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id
    {
        get => $"{DocumentType}|{DocumentId}";
        // EF Core private setter
        private set => _id = value;
    }

    private string? _id { get; set; }

    /// <summary>
    ///     Identifier of the document.
    /// </summary>
    public Guid DocumentId { get; set; }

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