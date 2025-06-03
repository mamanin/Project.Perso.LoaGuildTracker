using System.ComponentModel.DataAnnotations;
using WildGrowth.Options.Abstractions;

namespace WildGrowth.Options;

/// <summary>
///     Options for application insights.
/// </summary>
public class ApplicationInsightsOptions : ISettingOptions
{
    /// <summary>
    ///     The application insights connection string.
    /// </summary>
    [Required]
    public required string ConnectionString { get; init; }

    /// <inheritdoc />
    public static string OptionsKey
    {
        get => "ApplicationInsights";
    }
}
