using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response containing the shared code of a <see cref="Guild" />
/// </summary>
public class GuildSharedCodeResponse
{
    public required Guid SharedCode { get; init; }
}
