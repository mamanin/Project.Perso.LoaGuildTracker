using WildGrowth.Domain.Domain.Entities.AppData;

namespace WildGrowth.Application.Application.Models.Responses;

/// <summary>
///     Response containing the shared code of a <see cref="Guild"/>
/// </summary>
public class GuildSharedCodeResponse
{
    public required Guid SharedCode { get; init; }
}
