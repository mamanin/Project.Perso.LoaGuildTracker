using System.Text.Json.Serialization;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Events.Abstractions;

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
        private init => _id = value;
    }

    private string? _id { get; init; }

    /// <summary>
    ///     Identifier of the document.
    /// </summary>
    public Guid DocumentId { get; init; }

    /// <summary>
    ///     Type of the document.
    /// </summary>
    public abstract DocumentType DocumentType { get; protected init; }
}
