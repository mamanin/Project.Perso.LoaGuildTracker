using System.ComponentModel.DataAnnotations;
using WildGrowth.Options.Abstractions;

namespace WildGrowth.Options;

/// <summary>
///     Options for application configuration.
/// </summary>
public class AppConfigOptions : ISettingOptions
{
    /// <inheritdoc />
    public static string OptionsKey => "AppConfig";

    /// <summary>
    ///     App Configuration endpoint.
    /// </summary>
    [Required]
    public required string Endpoint { get; init; }
}
