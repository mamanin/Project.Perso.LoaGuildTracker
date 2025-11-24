namespace WildGrowth.Constants;

/// <summary>
///     Constants for event names.
/// </summary>
public static class EventNames
{
    public const string ResetCharacterTracker = nameof(ResetCharacterTracker);
    public const string CharacterTrackerUpdated = nameof(CharacterTrackerUpdated);
    public const string GuildCharacterTrackerReset = nameof(GuildCharacterTrackerReset);
    public const string GuildCharacterRegistrationCreated = nameof(GuildCharacterRegistrationCreated);
    public const string GuildCharacterRegistrationRemoved = nameof(GuildCharacterRegistrationRemoved);

    // Discord related event names
    public const string DiscordServerRegistrationCreated = nameof(DiscordServerRegistrationCreated);
    public const string DiscordChannelRegistrationCreated = nameof(DiscordChannelRegistrationCreated);
    public const string Error = nameof(Error);
}
