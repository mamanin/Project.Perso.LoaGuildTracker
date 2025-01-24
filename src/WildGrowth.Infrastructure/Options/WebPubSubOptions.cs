using System.ComponentModel.DataAnnotations;

namespace WildGrowth.Infrastructure.Options;

/// <summary>
///     Options for the web pub sub service.
/// </summary>
public class WebPubSubOptions
{
    /// <summary>
    ///		The options key.
    /// </summary>
    public const string OptionsKey = "WebPubSub";

    /// <summary>
    ///		Connection string to the web pub sub service.
    /// </summary>
    [Required]
    public required string ConnectionString { get; init; }

    /// <summary>
    ///		Connection string to the web pub sub service.
    /// </summary>
    [Required]
    public required string Hub { get; init; }
}
