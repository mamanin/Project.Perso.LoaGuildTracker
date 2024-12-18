using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Domain.Entities.AppData;

/// <summary>
///     Represents the guild entity.
/// </summary>
public record Guild : DocumentEntity
{
    /// <inheritdoc />
    public override DocumentType DocumentType => DocumentType.GuildDocument;

    /// <summary>
    ///     Identifier of the guild.
    /// </summary>
    public Guid GuildId
    {
        get => DocumentId;
        init => DocumentId = value;
    }

    /// <summary>
    ///     Name of the guild.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Guild master of the guild.
    /// </summary>
    public Guid Owner { get; init; }

    /// <summary>
    ///     Shared code of the guild.
    /// </summary>
    public Guid SharedCode { get; init; }

    /// <summary>
    ///     EF Private constructor.
    /// </summary>
    private Guild() { }
}
