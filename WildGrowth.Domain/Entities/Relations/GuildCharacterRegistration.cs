namespace WildGrowth.Domain.Entities.Relations;

public record GuildCharacterRegistration
{
    public Guid UserId { get; init; }
    public Guid GuildId { get; init; }
    public Guid CharacterId { get; init; }
}
