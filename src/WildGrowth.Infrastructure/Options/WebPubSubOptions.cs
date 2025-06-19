using System.ComponentModel.DataAnnotations;
using WildGrowth.Options.Abstractions;

namespace WildGrowth.Options;

/// <summary>
///     Options for the web pub sub service.
/// </summary>
public class WebPubSubOptions : ISettingOptions
{
    /// <inheritdoc />
    public static string OptionsKey => "WebPubSub";

    /// <summary>
    ///     Endpoint to the web pub sub service.
    /// </summary>
    [Required]
    public required string Endpoint { get; init; }

    /// <summary>
    ///     Hub name for the web pub sub service.
    /// </summary>
    [Required]
    public required string Hub { get; init; }
}
