namespace WildGrowth.Domain.Entities.Relations;

public record GuildUserRegistration
{
    public Guid UserId { get; init; }
    public Guid GuildId { get; init; }
    public required string GuildName { get; init; }
}
