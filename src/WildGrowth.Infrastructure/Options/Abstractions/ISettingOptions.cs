namespace WildGrowth.Options.Abstractions;

/// <summary>
///     Interface for setting options.
/// </summary>
public interface ISettingOptions
{
    /// <summary>
    ///     Options key for the setting options.
    /// </summary>
    static abstract string OptionsKey { get; }
}
