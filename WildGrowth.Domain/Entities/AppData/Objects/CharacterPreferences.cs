namespace WildGrowth.Domain.Entities.AppData.Objects;

public record CharacterPreferences
{
    public Guid CharacterId { get; init; }

    public required ICollection<TrackerItem> TrackerPreferences { get; init; } = default!;
}
