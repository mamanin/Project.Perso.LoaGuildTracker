using System.ComponentModel.DataAnnotations;
using WildGrowth.Options.Abstractions;

namespace WildGrowth.Options;

/// <summary>
///     Options for application settings.
/// </summary>
public class SettingsOptions : ISettingOptions
{
    /// <inheritdoc />
    public static string OptionsKey => "Settings";

    /// <summary>
    ///     Sentinel for application settings.
    /// </summary>
    [Required]
    public required string Sentinel { get; init; }
}
